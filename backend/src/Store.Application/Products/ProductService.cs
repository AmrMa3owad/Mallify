using Store.Application.Abstractions;
using Store.Application.Common;
using Store.Domain.Catalog;

namespace Store.Application.Products;

internal sealed class ProductService(
    IProductRepository products,
    ICategoryRepository categories,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IProductService
{
    public async Task<PagedResult<ProductDto>> SearchAsync(ProductSearchQuery query, CancellationToken cancellationToken)
    {
        var includeInactive = query.IncludeInactive && currentUser.IsAdmin;
        var page = await products.SearchAsync(query, includeInactive, cancellationToken);
        return page.Map(product => product.ToDto());
    }

    public async Task<ProductDto> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(id, cancellationToken);
        if (product is null || (!product.IsActive && !currentUser.IsAdmin))
        {
            throw new NotFoundException("Product", id);
        }

        return product.ToDto();
    }

    public async Task<ProductDto> CreateAsync(SaveProductRequest request, CancellationToken cancellationToken)
    {
        await EnsureCategoryExistsAsync(request.CategoryId, cancellationToken);

        var product = new Product(request.ToDetails(), request.StockQuantity, timeProvider.GetUtcNow().UtcDateTime);
        product.SetAvailability(request.IsActive);
        products.Add(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(product.Id, cancellationToken);
    }

    public async Task<ProductDto> UpdateAsync(Guid id, SaveProductRequest request, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Product", id);
        await EnsureCategoryExistsAsync(request.CategoryId, cancellationToken);

        product.UpdateDetails(request.ToDetails());
        product.SetStock(request.StockQuantity);
        product.SetAvailability(request.IsActive);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(product.Id, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Product", id);
        products.Remove(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureCategoryExistsAsync(Guid categoryId, CancellationToken cancellationToken)
    {
        if (!await categories.ExistsAsync(categoryId, cancellationToken))
        {
            throw new NotFoundException("Category", categoryId);
        }
    }
}
