using System.Text.Json.Serialization;

/// <summary>
/// The structured result of the parse step. Booking fields come from the free-text
/// request; the optional contact fields are picked up when the customer includes them.
/// </summary>
public sealed class ParsedBookingRequest
{
    [JsonPropertyName("destination")]
    public string? Destination { get; init; }

    [JsonPropertyName("check_in")]
    public string? CheckIn { get; init; }

    [JsonPropertyName("check_out")]
    public string? CheckOut { get; init; }

    [JsonPropertyName("adults")]
    public int? Adults { get; init; }

    [JsonPropertyName("budget_per_night")]
    public decimal? BudgetPerNight { get; init; }

    [JsonPropertyName("preferences")]
    public List<string> Preferences { get; init; } = [];

    [JsonPropertyName("full_name")]
    public string? FullName { get; init; }

    [JsonPropertyName("email")]
    public string? Email { get; init; }

    [JsonPropertyName("phone_number")]
    public string? PhoneNumber { get; init; }

    [JsonPropertyName("missing_fields")]
    public List<string> MissingFields { get; init; } = [];

    [JsonPropertyName("confidence_score")]
    public double ConfidenceScore { get; init; }
}
