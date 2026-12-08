using Store.Application.Common;
using Store.Application.Products;
using Store.Domain.Catalog;

namespace Store.Application.Abstractions;

public interface IProductRepository
{
    Task<PagedResult<Product>> SearchAsync(ProductSearchQuery query, bool includeInactive, CancellationToken cancellationToken);

    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Product>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);

    Task<int> CountInCategoryAsync(Guid categoryId, CancellationToken cancellationToken);

    Task<int> CountAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<Product>> GetLowStockAsync(int threshold, int take, CancellationToken cancellationToken);

    void Add(Product product);

    void Remove(Product product);
}
