using Renting.Application.Contracts;
using Renting.Application.Mediator;

namespace Renting.Application.UseCases.CreateVehicle;

/// <summary>
/// Represents the input required to create a new vehicle in the renting system.
/// </summary>
public sealed record CreateVehicleRequest(string Vin, string Make, string Model, DateTime ManufacturedAt)
    : IRequest<IOutputPort<CreateVehicleOutput>>;
