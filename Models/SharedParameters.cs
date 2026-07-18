namespace BookingAgent.Models;

/// <summary>
/// Global control values that belong to <em>no single agent</em>. They are read by
/// several agents and by the Policy, which is what keeps the system coherent:
/// changing one value here changes the behaviour of every component that reads it.
/// </summary>
/// <remarks>
/// Example: <see cref="RiskThreshold"/> is read by the Risk Agent (to set
/// <see cref="BookingState.RequiresHumanApproval"/>) and by the Booking Policy
/// (to decide <see cref="Enums.BookingDecision.EscalateToHuman"/>). If the two used
/// different values they could disagree about the same state.
/// </remarks>
public sealed class SharedParameters
{
    /// <summary>Below this confidence the system asks a clarifying question and adds risk.</summary>
    public double ConfidenceThreshold { get; init; } = 0.75;

    /// <summary>Above this risk the system escalates to a human.</summary>
    public double RiskThreshold { get; init; } = 0.6;

    /// <summary>Upper bound on controller retry loops (guards against infinite loops).</summary>
    public int MaxIterations { get; init; } = 3;

    /// <summary>Whether a payment always needs explicit approval.</summary>
    public bool ApprovalRequiredForPayment { get; init; } = true;

    /// <summary>Whether hotels without free cancellation must be filtered out.</summary>
    public bool FreeCancellationRequired { get; init; } = true;

    /// <summary>Currency used consistently across pricing and display.</summary>
    public string Currency { get; init; } = "EUR";
}
