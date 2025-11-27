using Renting.Application.Contracts;
using Renting.Application.Mediator;
using Renting.Domain.Ports;
using Renting.Domain.ValueObjects;

namespace Renting.Application.UseCases.GetVehicle;

/// <summary>
/// Handles requests to retrieve a vehicle by its identifier.
/// </summary>
public sealed class GetVehicleHandler : IRequestHandler<GetVehicleRequest, IOutputPort<GetVehicleOutput>>
{
    private readonly IVehicleRepository _vehicles;
    private readonly IOutputPort<GetVehicleOutput> _output;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetVehicleHandler"/> class.
    /// </summary>
    public GetVehicleHandler(
        IVehicleRepository vehicles,
        IOutputPort<GetVehicleOutput> output)
    {
        _vehicles = vehicles;
        _output = output;
    }

    /// <inheritdoc />
    public async Task<IOutputPort<GetVehicleOutput>> Handle(GetVehicleRequest request, CancellationToken cancellationToken)
    {
        var vehicleId = new VehicleId(request.VehicleId);
        var vehicle = await _vehicles.Get(vehicleId, cancellationToken);

        if (vehicle is null)
        {
            _output.NotFound("Vehículo no encontrado");
            return _output;
        }

        var output = new GetVehicleOutput(
            Id: vehicle.Id.Value,
            Vin: vehicle.Vin,
            Make: vehicle.Make,
            Model: vehicle.Model,
            Status: vehicle.Status.ToString());

        _output.Ok(output);
        return _output;
    }
}
