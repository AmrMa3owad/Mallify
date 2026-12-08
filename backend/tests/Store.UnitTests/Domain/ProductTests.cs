using Store.Domain.Catalog;
using Store.Domain.Common;

namespace Store.UnitTests.Domain;

public sealed class ProductTests
{
    [Fact]
    public void RemoveStock_reduces_the_quantity_in_stock()
    {
        var product = TestData.Product(stock: 5);

        product.RemoveStock(2);

        Assert.Equal(3, product.StockQuantity);
    }

    [Fact]
    public void RemoveStock_rejects_more_than_is_available()
    {
        var product = TestData.Product(stock: 1);

        var error = Assert.Throws<DomainException>(() => product.RemoveStock(2));

        Assert.Contains("Only 1", error.Message);
        Assert.Equal(1, product.StockQuantity);
    }

    [Fact]
    public void RemoveStock_rejects_inactive_products()
    {
        var product = TestData.Product();
        product.SetAvailability(false);

        Assert.Throws<DomainException>(() => product.RemoveStock(1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Price_must_be_positive(decimal price)
    {
        Assert.Throws<DomainException>(() => TestData.Product(price: price));
    }

    [Fact]
    public void Name_is_trimmed_and_required()
    {
        var details = new ProductDetails("  Lamp  ", "Bright.", 5m, null, Guid.NewGuid());
        var product = new Product(details, 1, TestData.Now);

        Assert.Equal("Lamp", product.Name);
        Assert.Throws<DomainException>(() => product.UpdateDetails(details with { Name = " " }));
    }
}
