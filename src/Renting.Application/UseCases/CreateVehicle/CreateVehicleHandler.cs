using Renting.Application.Contracts;
using Renting.Application.Mediator;
using Renting.Domain.Entities;
using Renting.Domain.Ports;
using Renting.Domain.Services;

namespace Renting.Application.UseCases.CreateVehicle;

/// <summary>
/// Handles vehicle creation requests by coordinating domain services and repositories.
/// </summary>
public sealed class CreateVehicleHandler : IRequestHandler<CreateVehicleRequest, IOutputPort<CreateVehicleOutput>>
{
    private readonly IVehicleRepository _vehicles;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOutputPort<CreateVehicleOutput> _output;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateVehicleHandler"/> class.
    /// </summary>
    public CreateVehicleHandler(
        IVehicleRepository vehicles,
        IUnitOfWork unitOfWork,
        IOutputPort<CreateVehicleOutput> output)
    {
        _vehicles = vehicles;
        _unitOfWork = unitOfWork;
        _output = output;
    }

    /// <inheritdoc />
    public async Task<IOutputPort<CreateVehicleOutput>> Handle(CreateVehicleRequest request, CancellationToken cancellationToken)
    {
        try
        {
            RentalPolicy.EnsureVehicleAge(request.ManufacturedAt);

            var vehicle = new Vehicle(
                id: default,
                vin: request.Vin,
                make: request.Make,
                model: request.Model,
                manufacturedAtUtc: request.ManufacturedAt,
                currentUtc: DateTime.UtcNow);

            await _vehicles.Add(vehicle, cancellationToken);
            await _unitOfWork.Commit(cancellationToken);

            _output.Ok(new CreateVehicleOutput(vehicle.Id.Value));
        }
        catch (Exception ex)
        {
            _output.Invalid(ex.Message);
        }

        return _output;
    }
}
