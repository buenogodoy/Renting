using Microsoft.AspNetCore.Mvc;
using Renting.Api.Presenters;
using Renting.Application.Contracts;
using Renting.Application.Mediator;
using Renting.Application.UseCases.RentVehicle;
using Renting.Application.UseCases.ReturnVehicle;

namespace Renting.Api.Controllers
{
    /// <summary>
    /// Exposes rental-related endpoints.
    /// </summary>
    [ApiController]
    [Route("rentals")]
    public sealed class RentalsController : ControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// Initializes a new instance of the <see cref="RentalsController"/> class.
        /// </summary>
        /// <param name="mediator">Application mediator.</param>
        public RentalsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Creates a new rental for a given vehicle and customer.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Rent(
            [FromBody] RentVehicleRequest request,
            CancellationToken cancellationToken)
        {
            var output = await _mediator.Send<IOutputPort<RentVehicleOutput>>(request, cancellationToken);
            var presenter = (WebApiPresenter<RentVehicleOutput>)output;
            return presenter.Result!;
        }

        /// <summary>
        /// Returns a vehicle and closes the corresponding rental.
        /// </summary>
        [HttpPost("{rentalId:guid}/return")]
        public async Task<IActionResult> Return(
            [FromRoute] Guid rentalId,
            CancellationToken cancellationToken)
        {
            var output = await _mediator.Send<IOutputPort<object>>(
                new ReturnVehicleRequest(rentalId),
                cancellationToken);

            var presenter = (WebApiPresenter<object>)output;
            return presenter.Result!;
        }
    }
}
