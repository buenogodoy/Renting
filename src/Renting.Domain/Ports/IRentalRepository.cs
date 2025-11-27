using Renting.Domain.Entities;
using Renting.Domain.ValueObjects;

namespace Renting.Domain.Ports;

public interface IRentalRepository
{
    Task Add(Rental rental, CancellationToken ct);
    Task<Rental?> Get(Guid rentalId, CancellationToken ct);
    Task<Rental?> GetActiveByVehicle(VehicleId vehicleId, CancellationToken ct);
    Task<bool> ExistsActiveByPerson(PersonId personId, CancellationToken ct);
    Task Update(Rental rental, CancellationToken ct);
}