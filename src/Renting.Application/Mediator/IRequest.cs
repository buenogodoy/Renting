namespace Renting.Application.Mediator
{
    /// <summary>
    /// Represents a typed request message handled by the mediator to produce a response.
    /// </summary>
    /// <typeparam name="TResponse">Type of the response produced by the handler.</typeparam>
    public interface IRequest<TResponse>
    {
    }
}
