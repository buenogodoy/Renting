using Renting.Application.Contracts;
using Renting.Application.Mediator;
using Renting.Domain.Ports;

namespace Renting.Application.UseCases.ListAvailableVehicles;

/// <summary>
/// Handles requests to list currently available vehicles.
/// </summary>
public sealed class ListAvailableHandler : IRequestHandler<ListAvailableRequest, IOutputPort<IReadOnlyList<ListAvailableItem>>>
{
    private readonly IVehicleRepository _vehicles;
    private readonly IOutputPort<IReadOnlyList<ListAvailableItem>> _output;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListAvailableHandler"/> class.
    /// </summary>
    public ListAvailableHandler(
        IVehicleRepository vehicles,
        IOutputPort<IReadOnlyList<ListAvailableItem>> output)
    {
        _vehicles = vehicles;
        _output = output;
    }

    /// <inheritdoc />
    public async Task<IOutputPort<IReadOnlyList<ListAvailableItem>>> Handle(ListAvailableRequest request, CancellationToken cancellationToken)
    {
        var vehicles = await _vehicles.FindAvailable(cancellationToken);

        var dto = vehicles
            .Select(v => new ListAvailableItem(
                Id: v.Id.Value,
                Vin: v.Vin,
                Make: v.Make,
                Model: v.Model))
            .ToList()
            .AsReadOnly();

        _output.Ok(dto);
        return _output;
    }
}
