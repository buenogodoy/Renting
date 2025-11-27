namespace Renting.Application.Mediator
{
    /// <summary>
    /// Defines the contract for a request handler capable of processing a specific request type.
    /// </summary>
    /// <typeparam name="TRequest">Type of the request being handled.</typeparam>
    /// <typeparam name="TResponse">Type of the response returned by the handler.</typeparam>
    public interface IRequestHandler<in TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        /// <summary>
        /// Handles the specified request and produces a response.
        /// </summary>
        /// <param name="request">Request instance to be processed.</param>
        /// <param name="cancellationToken">Optional cancellation token for the asynchronous operation.</param>
        /// <returns>Asynchronous task that resolves into the handler response.</returns>
        Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
    }
}
