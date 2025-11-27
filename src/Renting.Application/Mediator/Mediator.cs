namespace Renting.Application.Mediator
{
    /// <summary>
    /// Default implementation of <see cref="IMediator"/> that resolves request handlers from
    /// the dependency injection container and invokes their <c>Handle</c> method via reflection.
    /// </summary>
    public sealed class Mediator(IServiceProvider serviceProvider) : IMediator
    {
        private readonly IServiceProvider _serviceProvider =
            serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

        /// <inheritdoc />
        public Task<TResponse> Send<TResponse>(
            IRequest<TResponse> request,
            CancellationToken cancellationToken = default)
        {
            // CA1510 / IDE0270: usar helper de guard clause
            ArgumentNullException.ThrowIfNull(request);

            var requestType = request.GetType();
            var responseType = typeof(TResponse);

            // IRequestHandler<TRequest, TResponse>
            var handlerInterfaceType = typeof(IRequestHandler<,>).MakeGenericType(requestType, responseType);

            // Resolve handler
            var handler = _serviceProvider.GetService(handlerInterfaceType)
                          ?? throw new InvalidOperationException(
                              $"No IRequestHandler implementation was found for request type '{requestType.FullName}' " +
                              $"and response type '{responseType.FullName}'.");

            // Método Handle(TRequest, CancellationToken)
            var handleMethod = handlerInterfaceType.GetMethod("Handle")
                              ?? throw new InvalidOperationException(
                                  $"The handler type '{handlerInterfaceType.FullName}' does not contain a 'Handle' method " +
                                  "with the expected signature.");

            // Invoca Handle via reflexão: esperado Task<TResponse>
            var result = handleMethod.Invoke(handler, new object[] { request, cancellationToken });

            if (result is not Task<TResponse> typedTask)
            {
                throw new InvalidOperationException(
                    $"The handler '{handlerInterfaceType.FullName}' returned an unexpected result type " +
                    $"'{result?.GetType().FullName}'. Expected Task<{responseType.FullName}>.");
            }

            return typedTask;
        }
    }
}
