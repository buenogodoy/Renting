namespace Renting.Application.UseCases.GetVehicle;

/// <summary>
/// Represents the details of a single vehicle.
/// </summary>
public sealed record GetVehicleOutput(
    Guid Id,
    string Vin,
    string Make,
    string Model,
    string Status);
