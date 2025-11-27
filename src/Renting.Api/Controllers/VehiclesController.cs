using Microsoft.AspNetCore.Mvc;
using Renting.Api.Presenters;
using Renting.Application.Contracts;
using Renting.Application.Mediator;
using Renting.Application.UseCases.CreateVehicle;
using Renting.Application.UseCases.GetVehicle;
using Renting.Application.UseCases.ListAvailableVehicles;

namespace Renting.Api.Controllers
{
    /// <summary>
    /// Exposes vehicle-related endpoints.
    /// </summary>
    [ApiController]
    [Route("vehicles")]
    public sealed class VehiclesController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="VehiclesController"/> class.
        /// </summary>
        /// <param name="mediator">Application mediator.</param>
        public VehiclesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Creates a new vehicle in the system.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateVehicleRequest request,
            CancellationToken cancellationToken)
        {
            var output = await _mediator.Send<IOutputPort<CreateVehicleOutput>>(request, cancellationToken);
            var presenter = (WebApiPresenter<CreateVehicleOutput>)output;
            return presenter.Result!;
        }

        /// <summary>
        /// Lists available vehicles according to the specified filter.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> List(
            [FromQuery] bool? available,
            CancellationToken cancellationToken)
        {
            if (available == true)
            {
                var output = await _mediator.Send<IOutputPort<IReadOnlyList<ListAvailableItem>>>(
                    new ListAvailableRequest(),
                    cancellationToken);

                var presenter = (WebApiPresenter<IReadOnlyList<ListAvailableItem>>)output;
                return presenter.Result!;
            }

            return BadRequest(new { error = "Solo se soporta available=true" });
        }

        /// <summary>
        /// Retrieves a vehicle by its identifier, regardless of its availability.
        /// </summary>
        [HttpGet("{vehicleId:guid}")]
        public async Task<IActionResult> Get(
            [FromRoute] Guid vehicleId,
            CancellationToken cancellationToken)
        {
            var output = await _mediator.Send<IOutputPort<GetVehicleOutput>>(
                new GetVehicleRequest(vehicleId),
                cancellationToken);

            var presenter = (WebApiPresenter<GetVehicleOutput>)output;
            return presenter.Result!;
        }
    }
}
