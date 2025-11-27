namespace Renting.Application.Contracts
{
    /// <summary>
    /// Defines the contract for presenting the outcome of a use case execution.
    /// </summary>
    /// <typeparam name="T">Type of the successful response payload.</typeparam>
    public interface IOutputPort<in T>
    {
        /// <summary>
        /// Emits a successful response for the given payload.
        /// </summary>
        /// <param name="response">Use case response payload.</param>
        void Ok(T response);

        /// <summary>
        /// Emits a response that represents a validation or business rule error.
        /// </summary>
        /// <param name="message">Human-readable error message.</param>
        void Invalid(string message);

        /// <summary>
        /// Emits a response that indicates the requested resource was not found.
        /// </summary>
        /// <param name="message">Human-readable error message.</param>
        void NotFound(string message);

        /// <summary>
        /// Emits a response that indicates a business conflict was detected.
        /// </summary>
        /// <param name="message">Human-readable error message.</param>
        void Conflict(string message);
    }
}