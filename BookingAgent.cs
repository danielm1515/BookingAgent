using BookingAgent.Enums;
using BookingAgent.Models;
using Microsoft.Extensions.Logging;

/// <summary>
/// Step 2 of the pipeline. Filters the (mock) catalogue by the customer's budget and the
/// <see cref="SharedParameters.FreeCancellationRequired"/> rule, and records how confident
/// the system is that a viable booking exists.
/// </summary>
public sealed class HotelBookingAgent
{
    private readonly ILogger _logger;

    public HotelBookingAgent(ILogger logger)
    {
        _logger = logger;
    }

    // Mock catalogue from the assignment.
    private static readonly List<Hotel> Catalogue =
    [
        new Hotel("Berlin Central Hotel", 160m, true, 1.2),
        new Hotel("Budget Berlin Stay", 120m, false, 4.5),
        new Hotel("Premium Mitte Hotel", 210m, true, 0.8)
    ];

    public BookingState FindHotels(
        BookingState state,
        SharedParameters parameters)
    {
        // Can only filter by budget once we actually have one.
        if (state.BudgetPerNight is not decimal budgetPerNight)
        {
            _logger.LogInformation(
                "Booking Agent skipped: no budget available yet.");
            return state;
        }

        state.CandidateHotels = Catalogue
            .Where(hotel =>
                hotel.PricePerNight <= budgetPerNight &&
                (!parameters.FreeCancellationRequired ||
                 hotel.FreeCancellation))
            .ToList();

        state.BookingStatus = BookingStatus.HotelsFound;

        state.ConfidenceScore =
            state.CandidateHotels.Count > 0 ? 0.82 : 0.45;

        _logger.LogInformation(
            "Booking Agent found {HotelCount} matching hotels (confidence {Confidence}).",
            state.CandidateHotels.Count,
            state.ConfidenceScore);

        return state;
    }
}
