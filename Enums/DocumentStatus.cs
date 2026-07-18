namespace BookingAgent.Enums;

/// <summary>Result of the Document Verification Agent.</summary>
public enum DocumentStatus
{
    /// <summary>Documents have not been inspected yet.</summary>
    NotChecked = 0,

    /// <summary>At least one required field is missing.</summary>
    MissingFields,

    /// <summary>All required fields are present.</summary>
    Verified
}
