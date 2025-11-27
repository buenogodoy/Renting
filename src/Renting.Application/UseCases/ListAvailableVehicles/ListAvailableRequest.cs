using Renting.Application.Contracts;
using Renting.Application.Mediator;

namespace Renting.Application.UseCases.ListAvailableVehicles;

/// <summary>
/// Represents a request to list all available vehicles.
/// </summary>
public sealed record ListAvailableRequest()
    : IRequest<IOutputPort<IReadOnlyList<ListAvailableItem>>>;

/// <summary>
/// Represents a simplified projection of an available vehicle.
/// </summary>
public sealed record ListAvailableItem(Guid Id, string Vin, string Make, string Model);
