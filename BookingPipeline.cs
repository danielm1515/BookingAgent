using BookingAgent.Enums;
using BookingAgent.Models;
using BookingAgent.Policies;
using BookingAgent.Services;
using Microsoft.Extensions.Logging;

/// <summary>
/// The assignment's deterministic evaluation, exactly as specified:
/// booking → documents → code review → risk → policy, then the Controller maps the decision
/// to a final <see cref="BookingStatus"/>. Every step appends to the audit log.
/// It assumes the state is already parsed/populated, so it can be driven both by the
/// interactive controller (once a request is complete) and directly by the batch scenarios.
/// </summary>
public sealed class BookingPipeline
{
    private readonly HotelBookingAgent _bookingAgent;
    private readonly DocumentVerificationAgent _documentAgent;
    private readonly CodeReviewAgent _codeReviewAgent;
    private readonly RiskAgent _riskAgent;
    private readonly BookingPolicy _policy;
    private readonly SharedParameters _parameters;
    private readonly ILogger _logger;

    public BookingPipeline(
        HotelBookingAgent bookingAgent,
        DocumentVerificationAgent documentAgent,
        CodeReviewAgent codeReviewAgent,
        RiskAgent riskAgent,
        BookingPolicy policy,
        SharedParameters parameters,
        ILogger logger)
    {
        _bookingAgent = bookingAgent;
        _documentAgent = documentAgent;
        _codeReviewAgent = codeReviewAgent;
        _riskAgent = riskAgent;
        _policy = policy;
        _parameters = parameters;
        _logger = logger;
    }

    public BookingPolicyDecision Evaluate(BookingState state)
    {
        DateTimeOffset now = DateTimeOffset.UtcNow;

        state.BookingStatus = BookingStatus.RequestParsed;
        AuditLog.Add(state, "parse_user_request", "request_parsed", now);

        _bookingAgent.FindHotels(state, _parameters);
        AuditLog.Add(state, "booking_agent", "hotels_filtered", now);

        _documentAgent.Verify(state);
        AuditLog.Add(state, "document_verification_agent", state.DocumentsStatus.ToString(), now);

        _codeReviewAgent.Review(state);
        AuditLog.Add(state, "code_review_agent", state.BookingStatus.ToString(), now);

        _riskAgent.Assess(state, _parameters);
        AuditLog.Add(state, "risk_agent", $"risk_score={state.RiskScore}", now);

        BookingPolicyDecision decision = _policy.Evaluate(state, _parameters);
        AuditLog.Add(state, "policy", decision.ToString(), now);

        ApplyPolicyDecision(state, decision);
        AuditLog.Add(state, "controller", state.BookingStatus.ToString(), now);

        return decision;
    }

    private static void ApplyPolicyDecision(
        BookingState state,
        BookingPolicyDecision decision)
    {
        state.BookingStatus = decision switch
        {
            BookingPolicyDecision.StopDueToTechnicalIssue =>
                BookingStatus.StoppedTechnicalIssue,
            BookingPolicyDecision.EscalateToHuman =>
                BookingStatus.AwaitingHumanApproval,
            BookingPolicyDecision.RequestMissingDocuments =>
                BookingStatus.WaitingForMissingDocuments,
            BookingPolicyDecision.AskClarifyingQuestion =>
                BookingStatus.WaitingForUserClarification,
            BookingPolicyDecision.AskToRelaxConstraints =>
                BookingStatus.WaitingForRelaxedConstraints,
            BookingPolicyDecision.ProceedToBooking =>
                BookingStatus.ReadyToBook,
            _ => throw new ArgumentOutOfRangeException(
                nameof(decision), decision, "Unsupported booking policy decision.")
        };
    }
}
