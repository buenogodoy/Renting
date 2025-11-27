using System.Threading;
using System.Threading.Tasks;

namespace Renting.Application.Mediator
{
    /// <summary>
    /// Defines the contract for the application mediator responsible for dispatching request messages to their corresponding handlers.
    /// </summary>
    public interface IMediator
    {
        /// <summary>
        /// Dispatches a strongly typed request to its registered handler and returns the typed response.
        /// </summary>
        /// <typeparam name="TResponse">Type of the response returned by the handler.</typeparam>
        /// <param name="request">Request instance to be processed.</param>
        /// <param name="cancellationToken">Optional cancellation token for the asynchronous operation.</param>
        /// <returns>Asynchronous task that resolves into the handler response.</returns>
        Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
    }
}
