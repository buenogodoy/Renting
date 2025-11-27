using Renting.Domain.Entities;
using Renting.Domain.Enums;
using Renting.Domain.Ports;
using Renting.Domain.ValueObjects;
using System.Collections.Concurrent;

namespace Renting.Infrastructure.InMemory
{
    /// <summary>
    /// In-memory implementation of <see cref="IVehicleRepository"/> used for development and testing scenarios.
    /// </summary>
    public sealed class VehicleRepository : IVehicleRepository
    {
        private readonly ConcurrentDictionary<Guid, Vehicle> _store = new();

        /// <inheritdoc />
        public Task Add(Vehicle vehicle, CancellationToken ct)
        {
            _store[vehicle.Id.Value] = vehicle;
            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task<Vehicle?> Get(VehicleId id, CancellationToken ct)
        {
            _store.TryGetValue(id.Value, out var vehicle);
            return Task.FromResult(vehicle);
        }

        /// <inheritdoc />
        public Task<IReadOnlyList<Vehicle>> GetAll(CancellationToken ct)
        {
            var list = _store.Values.ToList().AsReadOnly();
            return Task.FromResult((IReadOnlyList<Vehicle>)list);
        }

        /// <inheritdoc />
        public Task<IReadOnlyList<Vehicle>> FindAvailable(CancellationToken ct)
        {
            var cutoff = DateTime.UtcNow.AddYears(-5);

            var list = _store.Values
                .Where(v =>
                    v.Status == VehicleStatus.Available &&
                    v.ManufacturedAtUtc >= cutoff)
                .ToList()
                .AsReadOnly();

            return Task.FromResult((IReadOnlyList<Vehicle>)list);
        }

        /// <inheritdoc />
        public Task Update(Vehicle vehicle, CancellationToken ct)
        {
            _store[vehicle.Id.Value] = vehicle;
            return Task.CompletedTask;
        }
    }
}
