namespace Store.Domain.Catalog;

/// <summary>The editable information that describes a product.</summary>
public sealed record ProductDetails(
    string Name,
    string Description,
    decimal Price,
    string? ImageUrl,
    Guid CategoryId);
