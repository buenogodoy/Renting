using Renting.Application.Contracts;
using Renting.Application.Mediator;

namespace Renting.Application.UseCases.GetVehicle;

/// <summary>
/// Represents a request to retrieve a vehicle by its identifier.
/// </summary>
public sealed record GetVehicleRequest(Guid VehicleId)
    : IRequest<IOutputPort<GetVehicleOutput>>;
