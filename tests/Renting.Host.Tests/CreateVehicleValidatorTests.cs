using Renting.Api.Validation;
using Renting.Application.UseCases.CreateVehicle;

namespace Renting.Host.Tests
{
    /// <summary>
    /// Provides tests for the <see cref="CreateVehicleValidator"/> component.
    /// </summary>
    public sealed class CreateVehicleValidatorTests
    {
        /// <summary>
        /// Verifies that a valid vehicle creation request passes validation.
        /// </summary>
        [Fact]
        public async Task ValidateAsync_Should_Pass_For_Valid_Request()
        {
            var validator = new CreateVehicleValidator();
            var request = new CreateVehicleRequest(
                Vin: "5YJ3E1EA7JF000001",
                Make: "Tesla",
                Model: "Model 3",
                ManufacturedAt: DateTime.UtcNow.AddYears(-1));

            var result = await validator.ValidateAsync(request, CancellationToken.None);

            Assert.True(result.IsValid);
            Assert.Empty(result.Errors);
        }

        /// <summary>
        /// Verifies that missing mandatory fields are reported as validation failures.
        /// </summary>
        [Fact]
        public async Task ValidateAsync_Should_Fail_For_Empty_Fields()
        {
            var validator = new CreateVehicleValidator();
            var request = new CreateVehicleRequest(
                Vin: string.Empty,
                Make: string.Empty,
                Model: string.Empty,
                ManufacturedAt: DateTime.UtcNow.AddYears(-1));

            var result = await validator.ValidateAsync(request, CancellationToken.None);

            Assert.False(result.IsValid);
            Assert.NotEmpty(result.Errors);
        }

        /// <summary>
        /// Verifies that a future manufacturing date is rejected by the validator.
        /// </summary>
        [Fact]
        public async Task ValidateAsync_Should_Fail_For_Future_Manufacturing_Date()
        {
            var validator = new CreateVehicleValidator();
            var futureDate = DateTime.UtcNow.AddDays(1);

            var request = new CreateVehicleRequest(
                Vin: "JHMFC16586C000002",
                Make: "Honda",
                Model: "Civic",
                ManufacturedAt: futureDate);

            var result = await validator.ValidateAsync(request, CancellationToken.None);

            Assert.False(result.IsValid);
        }
    }
}
