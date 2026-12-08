using Microsoft.EntityFrameworkCore;
using Store.Application.Abstractions;
using Store.Domain.Catalog;

namespace Store.Infrastructure.Persistence.Repositories;

internal sealed class CategoryRepository(StoreDbContext context) : ICategoryRepository
{
    public async Task<IReadOnlyList<(Category Category, int ProductCount)>> GetAllWithProductCountsAsync(
        CancellationToken cancellationToken)
    {
        var rows = await context.Categories
            .OrderBy(category => category.Name)
            .Select(category => new
            {
                Category = category,
                ProductCount = context.Products.Count(product => product.CategoryId == category.Id),
            })
            .ToListAsync(cancellationToken);

        return rows.Select(row => (row.Category, row.ProductCount)).ToList();
    }

    public Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Categories.FirstOrDefaultAsync(category => category.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) =>
        context.Categories.AnyAsync(category => category.Id == id, cancellationToken);

    public Task<bool> NameExistsAsync(string name, Guid? excludingId, CancellationToken cancellationToken)
    {
        var normalized = name.ToLower();
        return context.Categories.AnyAsync(
            category => category.Name.ToLower() == normalized && category.Id != excludingId,
            cancellationToken);
    }

    public void Add(Category category) => context.Categories.Add(category);

    public void Remove(Category category) => context.Categories.Remove(category);
}
