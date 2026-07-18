using BookingAgent.Enums;
using BookingAgent.Models;
using Microsoft.Extensions.Logging;

/// <summary>
/// Step 5 of the pipeline. Builds the <see cref="BookingState.RiskScore"/> from scratch on
/// every run (so a stale value can never leak in) and flags whether a human must approve.
/// Weights come straight from the assignment's <c>risk_agent</c>.
/// </summary>
public sealed class RiskAgent
{
    private readonly ILogger _logger;

    public RiskAgent(ILogger logger)
    {
        _logger = logger;
    }

    public BookingState Assess(
        BookingState state,
        SharedParameters parameters)
    {
        double riskScore = 0.0;

        if (state.DocumentsStatus == DocumentStatus.MissingFields)
        {
            riskScore += 0.4;
        }

        if (state.CandidateHotels.Count == 0)
        {
            riskScore += 0.3;
        }

        if (state.ConfidenceScore < parameters.ConfidenceThreshold)
        {
            riskScore += 0.2;
        }

        if (state.TechnicalIssues.Count > 0)
        {
            riskScore += 0.3;
        }

        state.RiskScore = Math.Round(riskScore, 2);
        state.RequiresHumanApproval =
            state.RiskScore > parameters.RiskThreshold;

        _logger.LogInformation(
            "Risk Agent: score {Risk} (requires approval: {Approval}).",
            state.RiskScore,
            state.RequiresHumanApproval);

        return state;
    }
}
