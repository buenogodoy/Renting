using System.Reflection;

namespace Renting.Api.Validation;

/// <summary>
/// Extension methods for registering custom validators.
/// </summary>
public static class ValidationServiceCollectionExtensions
{
    /// <summary>
    /// Registers all validators that implement <see cref="IValidator{T}"/> in the specified assemblies.
    /// </summary>
    /// <param name="services">Service collection.</param>
    /// <param name="assemblies">Assemblies to scan for validators.</param>
    /// <returns>The same service collection instance.</returns>
    public static IServiceCollection AddCustomValidators(this IServiceCollection services, params Assembly[] assemblies)
    {
        if (services is null) throw new ArgumentNullException(nameof(services));

        if (assemblies is null || assemblies.Length == 0)
        {
            assemblies = new[] { Assembly.GetExecutingAssembly() };
        }

        var validatorInterfaceType = typeof(IValidator<>);

        var validatorTypes =
            assemblies
                .SelectMany(a => a.GetTypes())
                .Where(t => !t.IsAbstract && !t.IsInterface)
                .Select(t => new
                {
                    ImplementationType = t,
                    ServiceInterfaces = t
                        .GetInterfaces()
                        .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == validatorInterfaceType)
                        .ToArray()
                })
                .Where(x => x.ServiceInterfaces.Length > 0);

        foreach (var typeInfo in validatorTypes)
        {
            foreach (var serviceInterface in typeInfo.ServiceInterfaces)
            {
                services.AddScoped(serviceInterface, typeInfo.ImplementationType);
            }
        }

        return services;
    }
}
