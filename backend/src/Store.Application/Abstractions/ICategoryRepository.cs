using Store.Domain.Catalog;

namespace Store.Application.Abstractions;

public interface ICategoryRepository
{
    Task<IReadOnlyList<(Category Category, int ProductCount)>> GetAllWithProductCountsAsync(CancellationToken cancellationToken);

    Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> NameExistsAsync(string name, Guid? excludingId, CancellationToken cancellationToken);

    void Add(Category category);

    void Remove(Category category);
}
