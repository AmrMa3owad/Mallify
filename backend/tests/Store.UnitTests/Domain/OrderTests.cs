using Store.Domain.Common;
using Store.Domain.Orders;

namespace Store.UnitTests.Domain;

public sealed class OrderTests
{
    private readonly Guid _customerId = Guid.NewGuid();

    [Fact]
    public void Place_reserves_stock_and_totals_the_lines()
    {
        var mug = TestData.Product(price: 12.50m, stock: 10);
        var tea = TestData.Product(price: 4m, stock: 3);

        var order = TestData.Order(_customerId, (mug, 2), (tea, 3));

        Assert.Equal(OrderStatus.Placed, order.Status);
        Assert.Equal(37m, order.Total);
        Assert.Equal(8, mug.StockQuantity);
        Assert.Equal(0, tea.StockQuantity);
    }

    [Fact]
    public void Place_keeps_a_snapshot_of_name_and_price()
    {
        var product = TestData.Product(price: 10m, name: "Original");
        var order = TestData.Order(_customerId, (product, 1));

        product.UpdateDetails(new("Renamed", "New text.", 99m, null, product.CategoryId));

        var item = Assert.Single(order.Items);
        Assert.Equal("Original", item.ProductName);
        Assert.Equal(10m, item.UnitPrice);
    }

    [Fact]
    public void Place_requires_at_least_one_line()
    {
        Assert.Throws<DomainException>(() => TestData.Order(_customerId));
    }

    [Fact]
    public void Place_rejects_the_same_product_twice()
    {
        var product = TestData.Product();

        Assert.Throws<DomainException>(() => TestData.Order(_customerId, (product, 1), (product, 1)));
    }

    [Fact]
    public void Cancelling_returns_stock()
    {
        var product = TestData.Product(stock: 5);
        var order = TestData.Order(_customerId, (product, 4));

        order.ChangeStatus(OrderStatus.Cancelled, [product]);

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(5, product.StockQuantity);
    }

    [Theory]
    [InlineData(OrderStatus.Placed, OrderStatus.Processing, true)]
    [InlineData(OrderStatus.Placed, OrderStatus.Shipped, false)]
    [InlineData(OrderStatus.Processing, OrderStatus.Shipped, true)]
    [InlineData(OrderStatus.Shipped, OrderStatus.Cancelled, false)]
    [InlineData(OrderStatus.Shipped, OrderStatus.Delivered, true)]
    public void Status_follows_the_allowed_lifecycle(OrderStatus from, OrderStatus to, bool allowed)
    {
        var product = TestData.Product();
        var order = TestData.Order(_customerId, (product, 1));
        MoveTo(order, from, product);

        Assert.Equal(allowed, order.CanMoveTo(to));
        if (!allowed)
        {
            Assert.Throws<DomainException>(() => order.ChangeStatus(to, [product]));
        }
    }

    [Fact]
    public void Only_placed_orders_can_be_cancelled_by_the_customer()
    {
        var product = TestData.Product();
        var order = TestData.Order(_customerId, (product, 1));
        Assert.True(order.CanBeCancelledByCustomer);

        order.ChangeStatus(OrderStatus.Processing, [product]);

        Assert.False(order.CanBeCancelledByCustomer);
    }

    private static void MoveTo(Order order, OrderStatus target, global::Store.Domain.Catalog.Product product)
    {
        OrderStatus[] path = [OrderStatus.Processing, OrderStatus.Shipped, OrderStatus.Delivered];
        foreach (var step in path.TakeWhile(_ => order.Status != target))
        {
            order.ChangeStatus(step, [product]);
        }
    }
}
