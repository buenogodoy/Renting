using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace Renting.Functional.Tests
{
    /// <summary>
    /// Provides end-to-end tests that validate the main application use case flow.
    /// </summary>
    public sealed class UseCasesFlowTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        /// <summary>
        /// Initializes a new instance of the <see cref="UseCasesFlowTests"/> class.
        /// </summary>
        /// <param name="factory">Web application factory used to bootstrap the API host.</param>
        public UseCasesFlowTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        /// <summary>
        /// Verifies the complete happy-path flow:
        /// create vehicle, list available, rent, hide from availability,
        /// return vehicle, and list it again as available.
        /// </summary>
        [Fact]
        public async Task Full_use_case_flow_should_succeed()
        {
            var client = _factory.CreateClient();

            // 1. Create a new vehicle
            var createRequest = new CreateVehicleDto(
                Vin: "5YJ3E1EA7JF000001",
                Make: "Tesla",
                Model: "Model 3",
                ManufacturedAt: DateTime.UtcNow.AddYears(-1));

            var createResponse = await client.PostAsJsonAsync("/vehicles", createRequest);
            Assert.Equal(HttpStatusCode.OK, createResponse.StatusCode);

            var createOutput = await createResponse.Content.ReadFromJsonAsync<CreateVehicleOutputDto>();
            Assert.NotNull(createOutput);
            Assert.NotEqual(Guid.Empty, createOutput!.VehicleId);

            var vehicleId = createOutput.VehicleId;

            // 2. List available vehicles – the newly created one must be visible
            var listResponse1 = await client.GetAsync("/vehicles?available=true");
            Assert.Equal(HttpStatusCode.OK, listResponse1.StatusCode);

            var listItems1 = await listResponse1.Content.ReadFromJsonAsync<List<ListAvailableItemDto>>();
            Assert.NotNull(listItems1);
            Assert.Contains(listItems1!, v => v.Id == vehicleId);

            // 3. Rent the vehicle
            var personId = Guid.NewGuid();
            var rentRequest = new RentVehicleDto(
                VehicleId: vehicleId,
                PersonId: personId);

            var rentResponse = await client.PostAsJsonAsync("/rentals", rentRequest);
            Assert.Equal(HttpStatusCode.OK, rentResponse.StatusCode);

            var rentOutput = await rentResponse.Content.ReadFromJsonAsync<RentVehicleOutputDto>();
            Assert.NotNull(rentOutput);
            Assert.NotEqual(Guid.Empty, rentOutput!.RentalId);

            var rentalId = rentOutput.RentalId;

            // 4. List available vehicles – the rented vehicle must not be present
            var listResponse2 = await client.GetAsync("/vehicles?available=true");
            Assert.Equal(HttpStatusCode.OK, listResponse2.StatusCode);

            var listItems2 = await listResponse2.Content.ReadFromJsonAsync<List<ListAvailableItemDto>>();
            Assert.NotNull(listItems2);
            Assert.DoesNotContain(listItems2!, v => v.Id == vehicleId);

            // 5. Return the vehicle
            var returnResponse = await client.PostAsync($"/rentals/{rentalId}/return", content: null);
            Assert.Equal(HttpStatusCode.OK, returnResponse.StatusCode);

            var returnPayload = await returnResponse.Content.ReadFromJsonAsync<ReturnVehicleOutputDto>();
            Assert.NotNull(returnPayload);
            Assert.True(returnPayload!.Ok);

            // 6. List available vehicles again – the vehicle must be available once more
            var listResponse3 = await client.GetAsync("/vehicles?available=true");
            Assert.Equal(HttpStatusCode.OK, listResponse3.StatusCode);

            var listItems3 = await listResponse3.Content.ReadFromJsonAsync<List<ListAvailableItemDto>>();
            Assert.NotNull(listItems3);
            Assert.Contains(listItems3!, v => v.Id == vehicleId);
        }

        private sealed record CreateVehicleDto(string Vin, string Make, string Model, DateTime ManufacturedAt);
        private sealed record CreateVehicleOutputDto(Guid VehicleId);
        private sealed record ListAvailableItemDto(Guid Id, string Vin, string Make, string Model);
        private sealed record RentVehicleDto(Guid VehicleId, Guid PersonId);
        private sealed record RentVehicleOutputDto(Guid RentalId);
        private sealed record ReturnVehicleOutputDto(bool Ok);
    }
}
