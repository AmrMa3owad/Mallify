namespace Store.Application.Abstractions;

/// <summary>Commits every change tracked during a use case as one atomic operation.</summary>
public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
