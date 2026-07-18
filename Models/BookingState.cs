using BookingAgent.Enums;

namespace BookingAgent.Models;

public class BookingState
{
    public string UserRequest { get; set; } = string.Empty;
    public string? Destination { get; set; }

    public DateOnly? CheckIn { get; set; }
    public DateOnly? CheckOut { get; set; }

    public int Adults { get; set; }
    public int Children { get; set; }
    public int Rooms { get; set; } = 1;

    public decimal? BudgetPerNight { get; set; }
    public string Currency { get; set; } = "EUR";

    public List<string> Preferences { get; set; } = [];

    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }

    public BookingStatus BookingStatus { get; set; }

    public List<Hotel> CandidateHotels { get; set; } = [];
    public Hotel? SelectedHotel { get; set; }

    /// <summary>Set once the booking is confirmed; makes the booked status sticky.</summary>
    public string? BookingReference { get; set; }

    public DocumentStatus DocumentsStatus { get; set; }

    public List<string> MissingFields { get; set; } = [];
    public List<string> TechnicalIssues { get; set; } = [];

    public double ConfidenceScore { get; set; }
    public double RiskScore { get; set; }

    public bool RequiresHumanApproval { get; set; }

    public List<AuditLogEntry> AuditLog { get; set; } = [];
}