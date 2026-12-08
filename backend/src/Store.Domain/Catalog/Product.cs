using System.Diagnostics.CodeAnalysis;
using Store.Domain.Common;

namespace Store.Domain.Catalog;

/// <summary>An item that can be sold. Owns its price and stock rules.</summary>
public sealed class Product : Entity
{
    public const int NameMaxLength = 120;
    public const int DescriptionMaxLength = 2000;
    public const int ImageUrlMaxLength = 500;

    private Product()
    {
        Name = string.Empty;
        Description = string.Empty;
    }

    public Product(ProductDetails details, int stockQuantity, DateTime createdAtUtc)
    {
        UpdateDetails(details);
        StockQuantity = Guard.NotNegative(stockQuantity, "Stock quantity");
        IsActive = true;
        CreatedAtUtc = createdAtUtc;
    }

    public string Name { get; private set; }

    public string Description { get; private set; }

    public decimal Price { get; private set; }

    public string? ImageUrl { get; private set; }

    public int StockQuantity { get; private set; }

    /// <summary>Inactive products stay in the database but are hidden from shoppers.</summary>
    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private init; }

    public Guid CategoryId { get; private set; }

    public Category? Category { get; private set; }

    public bool IsInStock => StockQuantity > 0;

    [MemberNotNull(nameof(Name), nameof(Description))]
    public void UpdateDetails(ProductDetails details)
    {
        Name = Guard.NotEmpty(details.Name, "Product name", NameMaxLength);
        Description = Guard.NotEmpty(details.Description, "Product description", DescriptionMaxLength);
        Price = Guard.Positive(details.Price, "Price");
        ImageUrl = Guard.Optional(details.ImageUrl, "Image URL", ImageUrlMaxLength);
        CategoryId = details.CategoryId;
    }

    public void SetStock(int quantity) => StockQuantity = Guard.NotNegative(quantity, "Stock quantity");

    public void SetAvailability(bool isActive) => IsActive = isActive;

    /// <summary>Takes items out of stock when an order is placed.</summary>
    public void RemoveStock(int quantity)
    {
        Guard.Positive(quantity, "Quantity");
        if (!IsActive)
        {
            throw new DomainException($"'{Name}' is no longer available.");
        }

        if (quantity > StockQuantity)
        {
            throw new DomainException($"Only {StockQuantity} of '{Name}' left in stock.");
        }

        StockQuantity -= quantity;
    }

    /// <summary>Puts items back into stock, for example when an order is cancelled.</summary>
    public void ReturnStock(int quantity) => StockQuantity += Guard.Positive(quantity, "Quantity");
}
