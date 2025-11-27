using Renting.Domain.Entities;
using Renting.Domain.Errors;
using Renting.Domain.Ports;
using Renting.Domain.ValueObjects;

namespace Renting.Domain.Services;

public sealed class RentalPolicy
{
    private readonly IRentalRepository _rentalRepo;

    public RentalPolicy(IRentalRepository rentalRepo)
    {
        _rentalRepo = rentalRepo;
    }

    public async Task EnsureCanRent(PersonId personId, Vehicle vehicle, CancellationToken ct)
    {
        if (!vehicle.IsAvailable()) throw new VehicleNotAvailableException();
        if (await _rentalRepo.ExistsActiveByPerson(personId, ct))
            throw new ActiveRentalExistsException();
    }

    public static void EnsureVehicleAge(DateTime manufacturedAt)
    {
        var maxAgeYears = 5;
        var cutoff = DateTime.UtcNow.AddYears(-maxAgeYears);
        if (manufacturedAt < cutoff) throw new VehicleTooOldException();
    }
}