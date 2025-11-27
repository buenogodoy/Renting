namespace Renting.Domain.Ports;

public interface IUnitOfWork
{
    Task Commit(CancellationToken ct);
}