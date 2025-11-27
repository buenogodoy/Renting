using Renting.Domain.Entities;
using Renting.Domain.Enums;
using Renting.Domain.Ports;
using Renting.Domain.ValueObjects;
using System.Collections.Concurrent;

namespace Renting.Infrastructure.InMemory
{
    /// <summary>
    /// In-memory implementation of <see cref="IRentalRepository"/> used for development and testing scenarios.
    /// </summary>
    public sealed class RentalRepository : IRentalRepository
    {
        private readonly ConcurrentDictionary<Guid, Rental> _store = new();

        /// <summary>
        /// Adds a new rental to the in-memory store.
        /// </summary>
        /// <param name="rental">Rental aggregate to add.</param>
        /// <param name="ct">Cancellation token.</param>
        public Task Add(Rental rental, CancellationToken ct)
        {
            _store[rental.Id] = rental;
            return Task.CompletedTask;
        }

        /// <summary>
        /// Gets a rental by its identifier.
        /// </summary>
        /// <param name="rentalId">Identifier of the rental.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The rental instance if found; otherwise, <c>null</c>.</returns>
        public Task<Rental?> Get(Guid rentalId, CancellationToken ct)
        {
            _store.TryGetValue(rentalId, out var rental);
            return Task.FromResult(rental);
        }

        /// <summary>
        /// Gets the active rental for a given vehicle, if any.
        /// </summary>
        /// <param name="vehicleId">Vehicle identifier.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The active rental instance if it exists; otherwise, <c>null</c>.</returns>
        public Task<Rental?> GetActiveByVehicle(VehicleId vehicleId, CancellationToken ct)
        {
            var rental = _store.Values
                .FirstOrDefault(x => x.VehicleId.Equals(vehicleId) && x.Status == RentalStatus.Active);

            return Task.FromResult(rental);
        }

        /// <summary>
        /// Determines whether an active rental exists for the specified person.
        /// </summary>
        /// <param name="personId">Person identifier.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns><c>true</c> if an active rental exists; otherwise, <c>false</c>.</returns>
        public Task<bool> ExistsActiveByPerson(PersonId personId, CancellationToken ct)
        {
            var customerId = CustomerId.Create(personId.ToString().AsSpan());

            var exists = _store.Values.Any(
                x => x.CustomerId.Equals(customerId) && x.Status == RentalStatus.Active);

            return Task.FromResult(exists);
        }

        /// <summary>
        /// Updates an existing rental in the in-memory store.
        /// </summary>
        /// <param name="rental">Rental aggregate to update.</param>
        /// <param name="ct">Cancellation token.</param>
        public Task Update(Rental rental, CancellationToken ct)
        {
            _store[rental.Id] = rental;
            return Task.CompletedTask;
        }
    }
}
