using Renting.Application.Contracts;
using Renting.Application.Mediator;
using Renting.Domain.Enums;
using Renting.Domain.Ports;
using Renting.Domain.ValueObjects;

namespace Renting.Application.UseCases.ReturnVehicle;

/// <summary>
/// Handles vehicle return operations by closing rentals and updating vehicle state.
/// </summary>
public sealed class ReturnVehicleHandler : IRequestHandler<ReturnVehicleRequest, IOutputPort<object>>
{
    private readonly IRentalRepository _rentals;
    private readonly IVehicleRepository _vehicles;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOutputPort<object> _output;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReturnVehicleHandler"/> class.
    /// </summary>
    public ReturnVehicleHandler(
        IRentalRepository rentals,
        IVehicleRepository vehicles,
        IUnitOfWork unitOfWork,
        IOutputPort<object> output)
    {
        _rentals = rentals;
        _vehicles = vehicles;
        _unitOfWork = unitOfWork;
        _output = output;
    }

    /// <inheritdoc />
    public async Task<IOutputPort<object>> Handle(ReturnVehicleRequest request, CancellationToken cancellationToken)
    {
        var rental = await _rentals.Get(request.RentalId, cancellationToken);
        if (rental is null)
        {
            _output.NotFound("Alquiler no encontrado");
            return _output;
        }

        if (rental.Status == RentalStatus.Closed)
        {
            _output.Invalid("El alquiler ya está cerrado");
            return _output;
        }

        var vehicle = await _vehicles.Get(new VehicleId(rental.VehicleId.Value), cancellationToken);
        if (vehicle is null)
        {
            _output.NotFound("Vehículo no encontrado");
            return _output;
        }

        rental.Close(DateTime.UtcNow);
        vehicle.MarkAvailable();

        await _rentals.Update(rental, cancellationToken);
        await _vehicles.Update(vehicle, cancellationToken);
        await _unitOfWork.Commit(cancellationToken);

        _output.Ok(new { ok = true });
        return _output;
    }
}
