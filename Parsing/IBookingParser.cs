using BookingAgent.Models;

namespace BookingAgent.Parsing;

/// <summary>
/// Turns a free-text customer message into a structured <see cref="ParsedBookingRequest"/>,
/// preserving values already present in <paramref name="state"/>.
/// </summary>
public interface IBookingParser
{
    Task<ParsedBookingRequest> ParseAsync(
        BookingState state,
        string userRequest,
        CancellationToken cancellationToken = default);
}
