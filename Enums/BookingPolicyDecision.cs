namespace BookingAgent.Enums;

/// <summary>
/// The single intent returned by the <see cref="BookingAgent.Policies.BookingPolicy"/>.
/// The order of the rules that produce these values <em>is</em> the policy (safety first).
/// Mirrors the assignment's <c>booking_policy</c> return values.
/// </summary>
public enum BookingPolicyDecision
{
    /// <summary>A technical problem was found; stop the booking.</summary>
    StopDueToTechnicalIssue,

    /// <summary>Risk is above the threshold; a human must approve.</summary>
    EscalateToHuman,

    /// <summary>Required customer documents are missing.</summary>
    RequestMissingDocuments,

    /// <summary>Confidence is too low; ask the customer to clarify.</summary>
    AskClarifyingQuestion,

    /// <summary>No hotel matched; ask the customer to relax constraints.</summary>
    AskToRelaxConstraints,

    /// <summary>All checks passed; the booking may proceed.</summary>
    ProceedToBooking
}
