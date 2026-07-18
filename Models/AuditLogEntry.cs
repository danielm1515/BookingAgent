using BookingAgent.Enums;

namespace BookingAgent.Models;

/// <summary>
/// One immutable line in the Audit Log. Together the entries make it possible to
/// reconstruct exactly why the system reached its final decision.
/// </summary>
public sealed record AuditLogEntry
{
    /// <summary>When the step ran.</summary>
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>Which agent, policy or controller step produced this entry.</summary>
    public required string Step { get; init; }

    /// <summary>What the step concluded (its decision or outcome).</summary>
    public required string Decision { get; init; }

    /// <summary>The booking status as it stood immediately after the step.</summary>
    public required BookingStatus BookingStatus { get; init; }

    /// <summary>The risk score as it stood immediately after the step.</summary>
    public required double RiskScore { get; init; }

    /// <summary>The confidence score as it stood immediately after the step.</summary>
    public required double ConfidenceScore { get; init; }

    /// <summary>Optional human-readable detail.</summary>
    public string? Note { get; init; }
}