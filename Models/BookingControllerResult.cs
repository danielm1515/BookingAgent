 
namespace BookingAgent.Models;

public sealed record BookingControllerResult(
    BookingState State,
    string Message);