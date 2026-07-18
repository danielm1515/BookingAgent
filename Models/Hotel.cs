namespace BookingAgent.Models;

/// <summary>A hotel offer from the (mock) catalogue.</summary>
/// <param name="Name">Display name of the hotel.</param>
/// <param name="PricePerNight">Price per night in <see cref="SharedParameters.Currency"/>.</param>
/// <param name="FreeCancellation">Whether the rate can be cancelled free of charge.</param>
/// <param name="DistanceFromCenterKm">Distance from the city centre, in kilometres.</param>
public sealed record Hotel(
    string Name,
    decimal PricePerNight,
    bool FreeCancellation,
    double DistanceFromCenterKm);
