using Store.Application.Abstractions;
using Store.Application.Common;
using Store.Domain.Catalog;

namespace Store.Application.Categories;

internal sealed class CategoryService(
    ICategoryRepository categories,
    IProductRepository products,
    IUnitOfWork unitOfWork) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var rows = await categories.GetAllWithProductCountsAsync(cancellationToken);
        return rows.Select(row => ToDto(row.Category, row.ProductCount)).ToList();
    }

    public async Task<CategoryDto> CreateAsync(SaveCategoryRequest request, CancellationToken cancellationToken)
    {
        await EnsureNameIsUniqueAsync(request.Name, excludingId: null, cancellationToken);

        var category = new Category(request.Name, request.Description);
        categories.Add(category);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(category, productCount: 0);
    }

    public async Task<CategoryDto> UpdateAsync(Guid id, SaveCategoryRequest request, CancellationToken cancellationToken)
    {
        var category = await GetExistingAsync(id, cancellationToken);
        await EnsureNameIsUniqueAsync(request.Name, id, cancellationToken);

        category.Rename(request.Name, request.Description);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var productCount = await products.CountInCategoryAsync(id, cancellationToken);
        return ToDto(category, productCount);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var category = await GetExistingAsync(id, cancellationToken);
        if (await products.CountInCategoryAsync(id, cancellationToken) > 0)
        {
            throw new ConflictException("Move or delete the products in this category before deleting it.");
        }

        categories.Remove(category);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Category> GetExistingAsync(Guid id, CancellationToken cancellationToken) =>
        await categories.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Category", id);

    private async Task EnsureNameIsUniqueAsync(string name, Guid? excludingId, CancellationToken cancellationToken)
    {
        if (await categories.NameExistsAsync(name.Trim(), excludingId, cancellationToken))
        {
            throw new ConflictException($"A category named '{name.Trim()}' already exists.");
        }
    }

    private static CategoryDto ToDto(Category category, int productCount) =>
        new(category.Id, category.Name, category.Description, productCount);
}
