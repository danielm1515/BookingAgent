using BookingAgent.Models;

namespace BookingAgent.Services;

/// <summary>
/// Appends immutable entries to the <see cref="BookingState.AuditLog"/> so the full
/// decision trail can be reconstructed after the fact. Mirrors the assignment's
/// <c>add_audit_log</c>.
/// </summary>
public static class AuditLog
{
    public static void Add(
        BookingState state,
        string step,
        string decision,
        DateTimeOffset timestamp,
        string? note = null)
    {
        state.AuditLog.Add(new AuditLogEntry
        {
            Timestamp = timestamp,
            Step = step,
            Decision = decision,
            BookingStatus = state.BookingStatus,
            RiskScore = state.RiskScore,
            ConfidenceScore = state.ConfidenceScore,
            Note = note
        });
    }
}
