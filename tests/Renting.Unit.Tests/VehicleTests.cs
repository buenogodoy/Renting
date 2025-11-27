using Renting.Domain.Entities;
using Renting.Domain.Enums;

namespace Renting.Unit.Tests
{
    /// <summary>
    /// Provides unit tests for the <see cref="Vehicle"/> aggregate.
    /// </summary>
    public sealed class VehicleTests
    {
        /// <summary>
        /// Verifies that a newly created vehicle is available and exposes normalized data.
        /// </summary>
        [Fact]
        public void Ctor_Should_Create_Available_Vehicle_With_Normalized_Data()
        {
            var now = DateTime.UtcNow;
            var vehicle = new Vehicle(
                id: default,
                vin: " 5yj3e1ea7jf000001 ",
                make: " tesla ",
                model: " model 3 ",
                manufacturedAtUtc: now.AddYears(-1),
                currentUtc: now);

            Assert.NotEqual(Guid.Empty, vehicle.Id.Value);
            Assert.Equal("5YJ3E1EA7JF000001", vehicle.Vin);
            Assert.Equal(VehicleStatus.Available, vehicle.Status);
            Assert.True(vehicle.IsAvailable());
        }

        /// <summary>
        /// Verifies that renting a vehicle transitions it to the rented state.
        /// </summary>
        [Fact]
        public void MarkRented_Should_Change_Status_To_Rented()
        {
            var now = DateTime.UtcNow;
            var vehicle = new Vehicle(
                id: default,
                vin: "JHMFC16586C000002",
                make: "Honda",
                model: "Civic",
                manufacturedAtUtc: now.AddYears(-1),
                currentUtc: now);

            vehicle.MarkRented();

            Assert.Equal(VehicleStatus.Rented, vehicle.Status);
            Assert.False(vehicle.IsAvailable());
        }

        /// <summary>
        /// Verifies that renting an already rented vehicle throws an exception.
        /// </summary>
        [Fact]
        public void MarkRented_Twice_Should_Throw()
        {
            var now = DateTime.UtcNow;
            var vehicle = new Vehicle(
                id: default,
                vin: "JHMFC16586C000003",
                make: "Honda",
                model: "Civic",
                manufacturedAtUtc: now.AddYears(-1),
                currentUtc: now);

            vehicle.MarkRented();

            Assert.Throws<InvalidOperationException>(() => vehicle.MarkRented());
        }

        /// <summary>
        /// Verifies that a rented vehicle can be marked as available again.
        /// </summary>
        [Fact]
        public void MarkAvailable_After_Rented_Should_Change_Status_To_Available()
        {
            var now = DateTime.UtcNow;
            var vehicle = new Vehicle(
                id: default,
                vin: "WVWZZZ1JZXW000004",
                make: "Volkswagen",
                model: "Golf",
                manufacturedAtUtc: now.AddYears(-1),
                currentUtc: now);

            vehicle.MarkRented();
            vehicle.MarkAvailable();

            Assert.Equal(VehicleStatus.Available, vehicle.Status);
            Assert.True(vehicle.IsAvailable());
        }

        /// <summary>
        /// Verifies that a retired vehicle cannot be rented or set back to available.
        /// </summary>
        [Fact]
        public void Retired_Vehicle_Should_Not_Allow_Rent_Or_Available()
        {
            var now = DateTime.UtcNow;
            var vehicle = new Vehicle(
                id: default,
                vin: "WBA3A5C51DF000005",
                make: "BMW",
                model: "320i",
                manufacturedAtUtc: now.AddYears(-6),
                currentUtc: now);

            vehicle.MarkRetired();

            Assert.Equal(VehicleStatus.Retired, vehicle.Status);

            Assert.Throws<InvalidOperationException>(() => vehicle.MarkRented());
            Assert.Throws<InvalidOperationException>(() => vehicle.MarkAvailable());
        }
    }
}
