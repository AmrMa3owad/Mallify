using System.ComponentModel.DataAnnotations;
using Store.Domain.Catalog;

namespace Store.Application.Products;

public sealed record ProductDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    string? ImageUrl,
    int StockQuantity,
    bool IsActive,
    Guid CategoryId,
    string CategoryName,
    DateTime CreatedAtUtc);

/// <summary>Everything an administrator can set when creating or editing a product.</summary>
public sealed record SaveProductRequest(
    [Required, MaxLength(Product.NameMaxLength)] string Name,
    [Required, MaxLength(Product.DescriptionMaxLength)] string Description,
    [Range(typeof(decimal), "0.01", "1000000")] decimal Price,
    [MaxLength(Product.ImageUrlMaxLength), Url] string? ImageUrl,
    [Range(0, 1_000_000)] int StockQuantity,
    Guid CategoryId,
    bool IsActive = true)
{
    public ProductDetails ToDetails() => new(Name, Description, Price, ImageUrl, CategoryId);
}

internal static class ProductMappings
{
    public static ProductDto ToDto(this Product product) => new(
        product.Id,
        product.Name,
        product.Description,
        product.Price,
        product.ImageUrl,
        product.StockQuantity,
        product.IsActive,
        product.CategoryId,
        product.Category?.Name ?? string.Empty,
        product.CreatedAtUtc);
}
