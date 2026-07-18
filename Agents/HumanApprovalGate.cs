using BookingAgent.Models;
using Microsoft.Extensions.Logging;

/// <summary>
/// The Human-in-the-Loop gate. When risk is high enough that the system cannot proceed on
/// its own authority, it notifies a human manager and pauses the booking. Mirrors the
/// assignment's <c>human_approval_gate</c> / <c>notify_human_manager</c>.
/// </summary>
public sealed class HumanApprovalGate
{
    private readonly ILogger _logger;

    public HumanApprovalGate(ILogger logger)
    {
        _logger = logger;
    }

    /// <summary>Returns true when the booking was paused for human approval.</summary>
    public bool RequestApproval(BookingState state)
    {
        if (!state.RequiresHumanApproval)
        {
            return false;
        }

        _logger.LogWarning(
            "HUMAN APPROVAL REQUIRED | status: {Status} | risk: {Risk} | missing: {Missing}",
            state.BookingStatus,
            state.RiskScore,
            state.MissingFields.Count == 0
                ? "none"
                : string.Join(", ", state.MissingFields));

        return true;
    }
}
