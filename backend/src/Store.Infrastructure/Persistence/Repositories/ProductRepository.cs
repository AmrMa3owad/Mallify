using Microsoft.EntityFrameworkCore;
using Store.Application.Abstractions;
using Store.Application.Common;
using Store.Application.Products;
using Store.Domain.Catalog;

namespace Store.Infrastructure.Persistence.Repositories;

internal sealed class ProductRepository(StoreDbContext context) : IProductRepository
{
    public Task<PagedResult<Product>> SearchAsync(
        ProductSearchQuery query,
        bool includeInactive,
        CancellationToken cancellationToken)
    {
        var products = context.Products.Include(product => product.Category).AsNoTracking();
        products = ApplyFilters(products, query, includeInactive);
        products = ApplySort(products, query.Sort);
        return products.ToPagedResultAsync(query.Page, query.PageSize, cancellationToken);
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Products
            .Include(product => product.Category)
            .FirstOrDefaultAsync(product => product.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Product>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) =>
        await context.Products.Where(product => ids.Contains(product.Id)).ToListAsync(cancellationToken);

    public Task<int> CountInCategoryAsync(Guid categoryId, CancellationToken cancellationToken) =>
        context.Products.CountAsync(product => product.CategoryId == categoryId, cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken) => context.Products.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<Product>> GetLowStockAsync(int threshold, int take, CancellationToken cancellationToken) =>
        await context.Products
            .Include(product => product.Category)
            .AsNoTracking()
            .Where(product => product.IsActive && product.StockQuantity <= threshold)
            .OrderBy(product => product.StockQuantity)
            .ThenBy(product => product.Name)
            .Take(take)
            .ToListAsync(cancellationToken);

    public void Add(Product product) => context.Products.Add(product);

    public void Remove(Product product) => context.Products.Remove(product);

    private static IQueryable<Product> ApplyFilters(IQueryable<Product> products, ProductSearchQuery query, bool includeInactive)
    {
        if (!includeInactive)
        {
            products = products.Where(product => product.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            products = products.Where(product =>
                product.Name.ToLower().Contains(term) || product.Description.ToLower().Contains(term));
        }

        if (query.CategoryId is { } categoryId)
        {
            products = products.Where(product => product.CategoryId == categoryId);
        }

        if (query.MinPrice is { } minPrice)
        {
            products = products.Where(product => product.Price >= minPrice);
        }

        if (query.MaxPrice is { } maxPrice)
        {
            products = products.Where(product => product.Price <= maxPrice);
        }

        if (query.InStockOnly)
        {
            products = products.Where(product => product.StockQuantity > 0);
        }

        return products;
    }

    private static IQueryable<Product> ApplySort(IQueryable<Product> products, ProductSort sort) => sort switch
    {
        ProductSort.PriceLowToHigh => products.OrderBy(product => product.Price).ThenBy(product => product.Name),
        ProductSort.PriceHighToLow => products.OrderByDescending(product => product.Price).ThenBy(product => product.Name),
        ProductSort.Name => products.OrderBy(product => product.Name),
        _ => products.OrderByDescending(product => product.CreatedAtUtc).ThenBy(product => product.Name),
    };
}
