using Store.Application.Common;

namespace Store.Application.Products;

public interface IProductService
{
    Task<PagedResult<ProductDto>> SearchAsync(ProductSearchQuery query, CancellationToken cancellationToken = default);

    Task<ProductDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<ProductDto> CreateAsync(SaveProductRequest request, CancellationToken cancellationToken = default);

    Task<ProductDto> UpdateAsync(Guid id, SaveProductRequest request, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
