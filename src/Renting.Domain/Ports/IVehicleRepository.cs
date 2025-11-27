using Renting.Domain.Entities;
using Renting.Domain.ValueObjects;

namespace Renting.Domain.Ports
{
    /// <summary>
    /// Defines persistence operations for vehicle aggregates.
    /// </summary>
    public interface IVehicleRepository
    {
        /// <summary>
        /// Adds a new vehicle to the store.
        /// </summary>
        Task Add(Vehicle vehicle, CancellationToken ct);

        /// <summary>
        /// Gets a vehicle by its identifier.
        /// </summary>
        Task<Vehicle?> Get(VehicleId id, CancellationToken ct);

        /// <summary>
        /// Gets all vehicles currently known by the store.
        /// </summary>
        Task<IReadOnlyList<Vehicle>> GetAll(CancellationToken ct);

        /// <summary>
        /// Finds vehicles that are currently available for renting.
        /// </summary>
        Task<IReadOnlyList<Vehicle>> FindAvailable(CancellationToken ct);

        /// <summary>
        /// Updates a vehicle in the store.
        /// </summary>
        Task Update(Vehicle vehicle, CancellationToken ct);
    }
}
