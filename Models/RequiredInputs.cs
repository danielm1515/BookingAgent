namespace BookingAgent.Models;

/// <summary>
/// The information a request must contain before the booking pipeline can evaluate it.
/// Used by the interactive controller to decide whether to keep gathering details or to
/// hand a complete request to the pipeline.
/// </summary>
public static class RequiredInputs
{
    /// <summary>Returns friendly names of everything still missing (empty when complete).</summary>
    public static List<string> Missing(BookingState state)
    {
        List<string> missing = [];

        if (string.IsNullOrWhiteSpace(state.Destination))
        {
            missing.Add("destination");
        }

        if (state.CheckIn is null)
        {
            missing.Add("check-in date");
        }

        if (state.CheckOut is null)
        {
            missing.Add("check-out date");
        }

        if (state.CheckIn is not null &&
            state.CheckOut is not null &&
            state.CheckOut <= state.CheckIn)
        {
            missing.Add("a check-out date after the check-in date");
        }

        if (state.Adults <= 0)
        {
            missing.Add("number of adults");
        }

        if (state.BudgetPerNight is null || state.BudgetPerNight <= 0)
        {
            missing.Add("budget per night");
        }

        if (string.IsNullOrWhiteSpace(state.FullName))
        {
            missing.Add("full name");
        }

        if (string.IsNullOrWhiteSpace(state.Email))
        {
            missing.Add("email");
        }

        if (string.IsNullOrWhiteSpace(state.PhoneNumber))
        {
            missing.Add("phone number");
        }

        return missing;
    }
}
