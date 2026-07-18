using BookingAgent.Enums;
using BookingAgent.Models;
using Microsoft.Extensions.Logging;

/// <summary>
/// Step 3 of the pipeline. Checks that the required customer contact details are present
/// and records any that are missing. Mirrors the assignment's
/// <c>document_verification_agent</c>.
/// </summary>
public sealed class DocumentVerificationAgent
{
    private readonly ILogger _logger;

    public DocumentVerificationAgent(ILogger logger)
    {
        _logger = logger;
    }

    public BookingState Verify(BookingState state)
    {
        List<string> missingFields = [];

        if (string.IsNullOrWhiteSpace(state.FullName))
        {
            missingFields.Add("full_name");
        }

        if (string.IsNullOrWhiteSpace(state.Email))
        {
            missingFields.Add("email");
        }

        if (string.IsNullOrWhiteSpace(state.PhoneNumber))
        {
            missingFields.Add("phone_number");
        }

        state.MissingFields = missingFields;

        if (missingFields.Count > 0)
        {
            state.DocumentsStatus = DocumentStatus.MissingFields;
            state.BookingStatus = BookingStatus.DocumentsIncomplete;
        }
        else
        {
            state.DocumentsStatus = DocumentStatus.Verified;
        }

        _logger.LogInformation(
            "Document Verification: {Status} (missing: {Missing}).",
            state.DocumentsStatus,
            missingFields.Count == 0 ? "none" : string.Join(", ", missingFields));

        return state;
    }
}
