using Microsoft.Extensions.DependencyInjection;
using Renting.Application.Mediator;

namespace Renting.Host.Tests
{
    /// <summary>
    /// Provides tests for the custom mediator implementation.
    /// </summary>
    public sealed class MediatorTests
    {
        /// <summary>
        /// Verifies that the mediator can resolve and execute a handler for a request type.
        /// </summary>
        [Fact]
        public async Task Send_Should_Invoke_Handler_And_Return_Response()
        {
            var services = new ServiceCollection();

            services.AddScoped<IMediator, Mediator>();
            services.AddScoped<IRequestHandler<TestRequest, string>, TestRequestHandler>();

            using var provider = services.BuildServiceProvider();
            var mediator = provider.GetRequiredService<IMediator>();

            var request = new TestRequest("ping");
            var result = await mediator.Send<string>(request, CancellationToken.None);

            Assert.Equal("pong: ping", result);
        }

        /// <summary>
        /// Verifies that sending a request without a registered handler throws an error.
        /// </summary>
        [Fact]
        public async Task Send_Without_Handler_Should_Throw()
        {
            var services = new ServiceCollection();

            services.AddScoped<IMediator, Mediator>();

            using var provider = services.BuildServiceProvider();
            var mediator = provider.GetRequiredService<IMediator>();

            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await mediator.Send<string>(new TestRequest("ping"), CancellationToken.None));
        }

        /// <summary>
        /// Represents a simple test request for mediator unit tests.
        /// </summary>
        private sealed record TestRequest(string Payload) : IRequest<string>;

        /// <summary>
        /// Handles <see cref="TestRequest"/> instances for mediator unit tests.
        /// </summary>
        private sealed class TestRequestHandler : IRequestHandler<TestRequest, string>
        {
            /// <inheritdoc />
            public Task<string> Handle(TestRequest request, CancellationToken cancellationToken)
            {
                var response = $"pong: {request.Payload}";
                return Task.FromResult(response);
            }
        }
    }
}
