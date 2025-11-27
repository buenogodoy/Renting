using Renting.Domain.Entities;
using Renting.Infrastructure.InMemory;

namespace Renting.Unit.Tests
{
    /// <summary>
    /// Provides unit tests for the in-memory <see cref="VehicleRepository"/>.
    /// </summary>
    public sealed class VehicleRepositoryTests
    {
        /// <summary>
        /// Verifies that recently manufactured vehicles are returned by <c>FindAvailable</c>.
        /// </summary>
        [Fact]
        public async Task FindAvailable_Should_Return_Only_Recent_Available_Vehicles()
        {
            var repository = new VehicleRepository();
            var now = DateTime.UtcNow;

            var recentVehicle = new Vehicle(
                id: default,
                vin: "5YJ3E1EA7JF000010",
                make: "Tesla",
                model: "Model 3",
                manufacturedAtUtc: now.AddYears(-1),
                currentUtc: now);

            var oldVehicle = new Vehicle(
                id: default,
                vin: "JHMFC16586C000011",
                make: "Honda",
                model: "Civic",
                manufacturedAtUtc: now.AddYears(-7),
                currentUtc: now.AddYears(-1));

            await repository.Add(recentVehicle, CancellationToken.None);
            await repository.Add(oldVehicle, CancellationToken.None);

            var available = await repository.FindAvailable(CancellationToken.None);

            Assert.Single(available);
            Assert.Equal(recentVehicle.Id.Value, available.Single().Id.Value);
        }

        /// <summary>
        /// Verifies that retired vehicles are not returned by <c>FindAvailable</c>.
        /// </summary>
        [Fact]
        public async Task FindAvailable_Should_Exclude_Retired_Vehicles()
        {
            var repository = new VehicleRepository();
            var now = DateTime.UtcNow;

            var vehicle = new Vehicle(
                id: default,
                vin: "WVWZZZ1JZXW000020",
                make: "Volkswagen",
                model: "Golf",
                manufacturedAtUtc: now.AddYears(-1),
                currentUtc: now);

            await repository.Add(vehicle, CancellationToken.None);

            vehicle.MarkRetired();
            await repository.Update(vehicle, CancellationToken.None);

            var available = await repository.FindAvailable(CancellationToken.None);

            Assert.Empty(available);
        }
    }
}
