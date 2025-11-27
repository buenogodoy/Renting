using Renting.Application.Contracts;
using Renting.Application.Mediator;
using Renting.Domain.Entities;
using Renting.Domain.Errors;
using Renting.Domain.Ports;
using Renting.Domain.Services;
using Renting.Domain.ValueObjects;

namespace Renting.Application.UseCases.RentVehicle;

/// <summary>
/// Handles rent operations by enforcing business rules and persisting rentals.
/// </summary>
public sealed class RentVehicleHandler : IRequestHandler<RentVehicleRequest, IOutputPort<RentVehicleOutput>>
{
    private readonly IVehicleRepository _vehicles;
    private readonly IRentalRepository _rentals;
    private readonly IUnitOfWork _unitOfWork;
    private readonly RentalPolicy _policy;
    private readonly IOutputPort<RentVehicleOutput> _output;

    /// <summary>
    /// Initializes a new instance of the <see cref="RentVehicleHandler"/> class.
    /// </summary>
    public RentVehicleHandler(
        IVehicleRepository vehicles,
        IRentalRepository rentals,
        IUnitOfWork unitOfWork,
        RentalPolicy policy,
        IOutputPort<RentVehicleOutput> output)
    {
        _vehicles = vehicles;
        _rentals = rentals;
        _unitOfWork = unitOfWork;
        _policy = policy;
        _output = output;
    }

    /// <inheritdoc />
    public async Task<IOutputPort<RentVehicleOutput>> Handle(RentVehicleRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var vehicleId = new VehicleId(request.VehicleId);
            var vehicle = await _vehicles.Get(vehicleId, cancellationToken);
            if (vehicle is null)
            {
                _output.NotFound("Vehículo no encontrado");
                return _output;
            }

            // Revalidate age at rent time
            RentalPolicy.EnsureVehicleAge(vehicle.ManufacturedAtUtc);

            var personId = new PersonId(request.PersonId);
            await _policy.EnsureCanRent(personId, vehicle, cancellationToken);

            vehicle.MarkRented();

            var customerId = CustomerId.Create(request.PersonId.ToString().AsSpan());
            var rental = new Rental(
                id: default,
                vehicleId: vehicleId,
                customerId: customerId,
                startAtUtc: DateTime.UtcNow);

            await _rentals.Add(rental, cancellationToken);
            await _vehicles.Update(vehicle, cancellationToken);
            await _unitOfWork.Commit(cancellationToken);

            _output.Ok(new RentVehicleOutput(rental.Id));
        }
        catch (ActiveRentalExistsException ex)
        {
            _output.Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _output.Invalid(ex.Message);
        }

        return _output;
    }
}
