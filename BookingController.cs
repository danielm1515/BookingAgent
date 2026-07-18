using System.Text.RegularExpressions;
using BookingAgent.Enums;
using BookingAgent.Models;
using BookingAgent.Parsing;
using Microsoft.Extensions.Logging;

/// <summary>
/// The conversational front-end. It parses and accumulates the customer's details, and while
/// anything required is still missing it simply asks for it. Only once the request is
/// complete does it hand off to the deterministic <see cref="BookingPipeline"/> and, when the
/// pipeline says the booking may proceed, let the customer choose a hotel and confirm it.
/// </summary>
public sealed class BookingController
{
    private readonly IBookingParser _parser;
    private readonly BookingPipeline _pipeline;
    private readonly HumanApprovalGate _approvalGate;
    private readonly ILogger _logger;

    public BookingController(
        IBookingParser parser,
        BookingPipeline pipeline,
        HumanApprovalGate approvalGate,
        ILogger logger)
    {
        _parser = parser;
        _pipeline = pipeline;
        _approvalGate = approvalGate;
        _logger = logger;
    }

    public async Task<BookingControllerResult> ProcessRequestAsync(
        BookingState state,
        string userRequest,
        CancellationToken cancellationToken = default)
    {
        state.UserRequest = userRequest;

        // Parse the latest message and merge it into what we already know.
        ParsedBookingRequest parsed =
            await _parser.ParseAsync(state, userRequest, cancellationToken);
        ApplyParsedRequest(state, parsed);

        // Gather phase: keep asking until the request is complete.
        List<string> missing = RequiredInputs.Missing(state);
        if (missing.Count > 0)
        {
            state.BookingStatus = BookingStatus.GatheringInfo;
            return new BookingControllerResult(
                state,
                "To book your stay I still need: " + string.Join(", ", missing) + ".");
        }

        // Evaluate phase: the request is complete, so run the assignment pipeline once.
        BookingPolicyDecision decision = _pipeline.Evaluate(state);

        if (decision == BookingPolicyDecision.ProceedToBooking)
        {
            FinalizeBooking(state, userRequest);
        }
        else if (decision == BookingPolicyDecision.EscalateToHuman)
        {
            _approvalGate.RequestApproval(state);
        }

        return new BookingControllerResult(state, BuildMessage(state, decision));
    }

    private static void ApplyParsedRequest(
        BookingState state,
        ParsedBookingRequest parsed)
    {
        if (!string.IsNullOrWhiteSpace(parsed.Destination))
        {
            state.Destination = parsed.Destination;
        }

        if (parsed.Adults.HasValue)
        {
            state.Adults = parsed.Adults.Value;
        }

        if (parsed.BudgetPerNight.HasValue)
        {
            state.BudgetPerNight = parsed.BudgetPerNight.Value;
        }

        if (parsed.Preferences.Count > 0)
        {
            state.Preferences = parsed.Preferences;
        }

        if (!string.IsNullOrWhiteSpace(parsed.FullName))
        {
            state.FullName = parsed.FullName;
        }

        if (!string.IsNullOrWhiteSpace(parsed.Email))
        {
            state.Email = parsed.Email;
        }

        if (!string.IsNullOrWhiteSpace(parsed.PhoneNumber))
        {
            state.PhoneNumber = parsed.PhoneNumber;
        }

        if (DateOnly.TryParse(parsed.CheckIn, out DateOnly checkIn))
        {
            state.CheckIn = checkIn;
        }

        if (DateOnly.TryParse(parsed.CheckOut, out DateOnly checkOut))
        {
            state.CheckOut = checkOut;
        }
    }

    // ---- Booking finalisation ------------------------------------------------

    /// <summary>
    /// Selects the hotel the customer named (or the only candidate when they say yes) and,
    /// once one is chosen, confirms the booking with a reference number.
    /// </summary>
    private static void FinalizeBooking(BookingState state, string userRequest)
    {
        Hotel? named = MatchHotel(userRequest, state.CandidateHotels);
        if (named is not null)
        {
            state.SelectedHotel = named;
        }

        bool wantsToBook = named is not null || ExpressesBookingIntent(userRequest);

        if (state.SelectedHotel is null &&
            state.CandidateHotels.Count == 1 &&
            wantsToBook)
        {
            state.SelectedHotel = state.CandidateHotels[0];
        }

        if (state.BookingReference is not null)
        {
            state.BookingStatus = BookingStatus.Booked;
        }
        else if (state.SelectedHotel is not null && wantsToBook)
        {
            state.BookingReference =
                "BK-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
            state.BookingStatus = BookingStatus.Booked;
        }
    }

    private static Hotel? MatchHotel(string userRequest, List<Hotel> candidates)
    {
        string request = userRequest.ToLowerInvariant();

        return candidates.FirstOrDefault(hotel =>
        {
            List<string> tokens = hotel.Name
                .ToLowerInvariant()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Where(token => token.Length > 2 && token != "hotel")
                .ToList();

            return tokens.Count > 0 && tokens.All(request.Contains);
        });
    }

    private static readonly string[] BookingIntentWords =
        ["book", "confirm", "yes", "yeah", "yep", "proceed", "reserve", "sure", "okay"];

    private static bool ExpressesBookingIntent(string userRequest)
    {
        string request = userRequest.ToLowerInvariant();
        return BookingIntentWords.Any(word => Regex.IsMatch(request, $@"\b{word}\b"));
    }

    // ---- Messages ------------------------------------------------------------

    private static string BuildMessage(BookingState state, BookingPolicyDecision decision)
    {
        return decision switch
        {
            BookingPolicyDecision.ProceedToBooking =>
                BuildBookingMessage(state),

            // The request is complete by this point, so "clarify" and "relax" both mean the
            // same thing: no hotel matched the customer's constraints.
            BookingPolicyDecision.AskToRelaxConstraints or
            BookingPolicyDecision.AskClarifyingQuestion =>
                "I could not find a hotel matching your requirements. " +
                "Would you like to increase your budget or drop the free-cancellation requirement?",

            BookingPolicyDecision.EscalateToHuman =>
                $"This booking needs human approval (risk {state.RiskScore}). A manager has been notified.",

            BookingPolicyDecision.StopDueToTechnicalIssue =>
                "The booking stopped because of a technical issue: " +
                string.Join("; ", state.TechnicalIssues),

            BookingPolicyDecision.RequestMissingDocuments =>
                "Before the booking can continue, please provide: " +
                string.Join(", ", state.MissingFields) + ".",

            _ => "The booking request could not be processed."
        };
    }

    private static string BuildBookingMessage(BookingState state)
    {
        if (state.BookingStatus == BookingStatus.Booked &&
            state.SelectedHotel is not null)
        {
            return "Booking confirmed! " +
                   $"{state.SelectedHotel.Name} for {state.SelectedHotel.PricePerNight} " +
                   $"{state.Currency} per night, " +
                   $"{state.CheckIn:yyyy-MM-dd} to {state.CheckOut:yyyy-MM-dd}. " +
                   $"Confirmation reference: {state.BookingReference}.";
        }

        IEnumerable<string> hotelLines = state.CandidateHotels.Select(hotel =>
            $"  - {hotel.Name}: {hotel.PricePerNight} {state.Currency} per night, " +
            $"free cancellation: {hotel.FreeCancellation}, " +
            $"{hotel.DistanceFromCenterKm} km from the centre");

        return "All checks passed. Please choose a hotel to book:" + Environment.NewLine +
               string.Join(Environment.NewLine, hotelLines) + Environment.NewLine +
               "Reply with the hotel name (e.g. \"book Berlin Central Hotel\") to confirm.";
    }
}
