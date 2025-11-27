using Renting.Application.Contracts;
using Renting.Application.Mediator;

namespace Renting.Application.UseCases.RentVehicle;

/// <summary>
/// Represents a request to create a new rental for a vehicle.
/// </summary>
public sealed record RentVehicleRequest(Guid VehicleId, Guid PersonId)
    : IRequest<IOutputPort<RentVehicleOutput>>;

/// <summary>
/// Represents the output of a successful rent operation.
/// </summary>
public sealed record RentVehicleOutput(Guid RentalId);
