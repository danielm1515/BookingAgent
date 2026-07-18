namespace BookingAgent.Enums;

/// <summary>
/// The lifecycle status of a booking request. Replaces the magic status strings
/// used in the Python reference implementation (e.g. "waiting_for_missing_documents").
/// </summary>
public enum BookingStatus
{
    /// <summary>Nothing has been processed yet. Default value of a new state.</summary>
    NewRequest = 0,

    /// <summary>Still collecting the information needed before the request can be evaluated.</summary>
    GatheringInfo,

    /// <summary>The free-text request has been translated into structured fields.</summary>
    RequestParsed,

    /// <summary>The Booking Agent produced a candidate hotel list (possibly empty).</summary>
    HotelsFound,

    /// <summary>Required customer details are missing.</summary>
    DocumentsIncomplete,

    /// <summary>The Customer Support Agent answered a side-question from the customer.</summary>
    SupportAnswered,

    /// <summary>The system has gone back to the customer and is waiting for an answer.</summary>
    AwaitingCustomerResponse,

    /// <summary>Technical validation succeeded.</summary>
    TechnicalReviewPassed,

    /// <summary>Technical validation failed.</summary>
    TechnicalReviewFailed,

    // ---- Terminal statuses assigned by the Controller from the policy decision ----

    /// <summary>Final: stopped because of a technical problem.</summary>
    StoppedTechnicalIssue,

    /// <summary>Final: paused, waiting for a human approver.</summary>
    AwaitingHumanApproval,

    /// <summary>Final: waiting for the user to supply missing details.</summary>
    WaitingForMissingDocuments,

    /// <summary>Final: waiting for the user to clarify an ambiguous request.</summary>
    WaitingForUserClarification,

    /// <summary>Final: waiting for the user to relax budget/cancellation constraints.</summary>
    WaitingForRelaxedConstraints,

    /// <summary>All checks passed, the booking may proceed. Awaiting hotel choice/confirmation.</summary>
    ReadyToBook,

    /// <summary>Final: a specific hotel was chosen and the booking is confirmed.</summary>
    Booked,

    /// <summary>Final: a human approver rejected the booking.</summary>
    RejectedByHuman
}
