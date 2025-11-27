using Renting.Application.Contracts;
using Renting.Application.Mediator;

namespace Renting.Application.UseCases.ReturnVehicle;

/// <summary>
/// Represents a request to close an active rental and return the vehicle.
/// </summary>
public sealed record ReturnVehicleRequest(Guid RentalId)
    : IRequest<IOutputPort<object>>;
