using Store.Application.Abstractions;

namespace Store.Infrastructure.Persistence;

internal sealed class UnitOfWork(StoreDbContext context) : IUnitOfWork
{
    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
