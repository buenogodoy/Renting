using Renting.Domain.Ports;

namespace Renting.Infrastructure.InMemory;

public sealed class UnitOfWork : IUnitOfWork
{ 
    public Task Commit(CancellationToken ct) => Task.CompletedTask; 
}