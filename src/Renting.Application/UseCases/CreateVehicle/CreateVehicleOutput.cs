namespace Renting.Application.UseCases.CreateVehicle;

/// <summary>
/// Represents the output of a successful vehicle creation operation.
/// </summary>
public sealed record CreateVehicleOutput(Guid VehicleId);
