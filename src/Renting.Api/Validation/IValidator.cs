namespace Renting.Api.Validation;

/// <summary>
/// Represents a validator for a specific model type.
/// </summary>
/// <typeparam name="T">Type of the model being validated.</typeparam>
public interface IValidator<in T>
{
    /// <summary>
    /// Validates the provided instance asynchronously.
    /// </summary>
    /// <param name="instance">Instance to validate.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Validation result.</returns>
    Task<ValidationResult> ValidateAsync(T instance, CancellationToken cancellationToken = default);
}
