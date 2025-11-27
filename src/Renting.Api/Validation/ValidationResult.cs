using System.Collections.Generic;

namespace Renting.Api.Validation;

/// <summary>
/// Represents a single validation failure.
/// </summary>
public sealed class ValidationFailure
{
    /// <summary>
    /// Gets or sets the name of the property that failed validation.
    /// </summary>
    public string PropertyName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the validation error message.
    /// </summary>
    public string ErrorMessage { get; set; } = string.Empty;
}

/// <summary>
/// Represents the result of a validation execution.
/// </summary>
public sealed class ValidationResult
{
    /// <summary>
    /// Gets the collection of validation failures.
    /// </summary>
    public IList<ValidationFailure> Errors { get; } = new List<ValidationFailure>();

    /// <summary>
    /// Gets a value indicating whether the validation succeeded.
    /// </summary>
    public bool IsValid => Errors.Count == 0;
}
