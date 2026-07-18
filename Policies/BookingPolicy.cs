using BookingAgent.Enums;
using BookingAgent.Models;
using Microsoft.Extensions.Logging;

namespace BookingAgent.Policies;

/// <summary>
/// A pure function from state to intent: it books nothing and calls no API, it only returns
/// a single <see cref="BookingPolicyDecision"/>. The order of the rules <em>is</em> the
/// policy (safety first) and matches the assignment's <c>booking_policy</c>.
/// </summary>
public sealed class BookingPolicy
{
    private readonly ILogger _logger;

    public BookingPolicy(ILogger logger)
    {
        _logger = logger;
    }

    public BookingPolicyDecision Evaluate(
        BookingState state,
        SharedParameters parameters)
    {
        BookingPolicyDecision decision;

        if (state.TechnicalIssues.Count > 0)
        {
            decision = BookingPolicyDecision.StopDueToTechnicalIssue;
        }
        else if (state.RiskScore > parameters.RiskThreshold)
        {
            decision = BookingPolicyDecision.EscalateToHuman;
        }
        else if (state.DocumentsStatus == DocumentStatus.MissingFields)
        {
            decision = BookingPolicyDecision.RequestMissingDocuments;
        }
        else if (state.ConfidenceScore < parameters.ConfidenceThreshold)
        {
            decision = BookingPolicyDecision.AskClarifyingQuestion;
        }
        else if (state.CandidateHotels.Count == 0)
        {
            decision = BookingPolicyDecision.AskToRelaxConstraints;
        }
        else
        {
            decision = BookingPolicyDecision.ProceedToBooking;
        }

        _logger.LogInformation(
            "Booking Policy returned decision: {Decision}",
            decision);

        return decision;
    }
}
