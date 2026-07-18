using BookingAgent.Enums;
using BookingAgent.Models;
using Microsoft.Extensions.Logging;

/// <summary>
/// Step 4 of the pipeline (the assignment's <c>code_review_agent</c>). Performs technical
/// validation of the state and records any <see cref="BookingState.TechnicalIssues"/>.
/// </summary>
public sealed class CodeReviewAgent
{
    private readonly ILogger _logger;

    public CodeReviewAgent(ILogger logger)
    {
        _logger = logger;
    }

    public BookingState Review(BookingState state)
    {
        List<string> issues = [];

        if (state.CheckIn is null || state.CheckOut is null)
        {
            issues.Add("check-in or check-out date is missing or invalid");
        }
        else if (state.CheckOut <= state.CheckIn)
        {
            issues.Add("check_out must be after check_in");
        }

        if (state.BudgetPerNight is null || state.BudgetPerNight <= 0)
        {
            issues.Add("budget_per_night must be greater than zero");
        }

        state.TechnicalIssues = issues;

        state.BookingStatus = issues.Count > 0
            ? BookingStatus.TechnicalReviewFailed
            : BookingStatus.TechnicalReviewPassed;

        _logger.LogInformation(
            "Code Review: {Status} ({Count} issue(s)).",
            state.BookingStatus,
            issues.Count);

        return state;
    }
}
