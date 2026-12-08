using System.ComponentModel.DataAnnotations;

namespace Store.Application.Products;

public enum ProductSort
{
    Newest = 0,
    PriceLowToHigh = 1,
    PriceHighToLow = 2,
    Name = 3,
}

/// <summary>Filters, sorting and paging for the product catalog.</summary>
public sealed record ProductSearchQuery
{
    public const int MaxPageSize = 100;

    [MaxLength(100)]
    public string? Search { get; init; }

    public Guid? CategoryId { get; init; }

    [Range(0, double.MaxValue)]
    public decimal? MinPrice { get; init; }

    [Range(0, double.MaxValue)]
    public decimal? MaxPrice { get; init; }

    public bool InStockOnly { get; init; }

    /// <summary>Only honoured for administrators; shoppers never see inactive products.</summary>
    public bool IncludeInactive { get; init; }

    public ProductSort Sort { get; init; } = ProductSort.Newest;

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, MaxPageSize)]
    public int PageSize { get; init; } = 12;
}
