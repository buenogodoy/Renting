using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Renting.Application.Mediator;

/// <summary>
/// Extension methods for registering the custom mediator and handlers.
/// </summary>
public static class MediatorServiceCollectionExtensions
{
    /// <summary>
    /// Registers the mediator implementation and all request handlers found in the specified assemblies.
    /// </summary>
    /// <param name="services">Service collection.</param>
    /// <param name="assemblies">Assemblies to scan for handlers.</param>
    /// <returns>The same service collection instance.</returns>
    public static IServiceCollection AddApplicationMediator(this IServiceCollection services, params Assembly[] assemblies)
    {
        if (services is null) throw new ArgumentNullException(nameof(services));

        if (assemblies is null || assemblies.Length == 0)
        {
            assemblies = new[] { Assembly.GetExecutingAssembly() };
        }

        services.AddScoped<IMediator, Mediator>();

        var handlerInterfaceType = typeof(IRequestHandler<,>);

        var handlerTypes =
            assemblies
                .SelectMany(a => a.GetTypes())
                .Where(t => !t.IsAbstract && !t.IsInterface)
                .Select(t => new
                {
                    ImplementationType = t,
                    ServiceInterfaces = t
                        .GetInterfaces()
                        .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerInterfaceType)
                        .ToArray()
                })
                .Where(x => x.ServiceInterfaces.Length > 0);

        foreach (var typeInfo in handlerTypes)
        {
            foreach (var serviceInterface in typeInfo.ServiceInterfaces)
            {
                services.AddScoped(serviceInterface, typeInfo.ImplementationType);
            }
        }

        return services;
    }
}
