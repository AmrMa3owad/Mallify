using NSubstitute;
using Store.Application.Abstractions;
using Store.Application.Common;
using Store.Application.Orders;
using Store.Domain.Catalog;
using Store.Domain.Orders;

namespace Store.UnitTests.Application;

public sealed class OrderServiceTests
{
    private readonly Guid _customerId = Guid.NewGuid();
    private readonly IOrderRepository _orders = Substitute.For<IOrderRepository>();
    private readonly IProductRepository _products = Substitute.For<IProductRepository>();
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IOrderService _service;

    public OrderServiceTests()
    {
        _currentUser.UserId.Returns(_customerId);
        _service = new OrderService(_orders, _products, _currentUser, _unitOfWork, TimeProvider.System);
    }

    [Fact]
    public async Task Place_creates_an_order_for_the_signed_in_customer()
    {
        var product = TestData.Product(price: 20m, stock: 5);
        GivenProducts(product);

        var order = await _service.PlaceAsync(Request((product.Id, 2)));

        Assert.Equal(_customerId, order.CustomerId);
        Assert.Equal(40m, order.Total);
        Assert.Equal(3, product.StockQuantity);
        _orders.Received(1).Add(Arg.Any<Order>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Place_fails_when_a_product_does_not_exist()
    {
        GivenProducts();

        await Assert.ThrowsAsync<NotFoundException>(() => _service.PlaceAsync(Request((Guid.NewGuid(), 1))));
        _orders.DidNotReceive().Add(Arg.Any<Order>());
    }

    [Fact]
    public async Task Place_requires_a_signed_in_user()
    {
        _currentUser.UserId.Returns((Guid?)null);

        await Assert.ThrowsAsync<UnauthenticatedException>(() => _service.PlaceAsync(Request((Guid.NewGuid(), 1))));
    }

    [Fact]
    public async Task Customers_cannot_read_other_customers_orders()
    {
        var someoneElsesOrder = TestData.Order(Guid.NewGuid(), (TestData.Product(), 1));
        _orders.GetByIdAsync(someoneElsesOrder.Id, Arg.Any<CancellationToken>()).Returns(someoneElsesOrder);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(someoneElsesOrder.Id));
    }

    [Fact]
    public async Task Admins_can_read_any_order()
    {
        _currentUser.IsAdmin.Returns(true);
        var order = TestData.Order(Guid.NewGuid(), (TestData.Product(), 1));
        _orders.GetByIdAsync(order.Id, Arg.Any<CancellationToken>()).Returns(order);

        var result = await _service.GetByIdAsync(order.Id);

        Assert.Equal(order.Id, result.Id);
    }

    [Fact]
    public async Task Cancelling_my_order_returns_stock()
    {
        var product = TestData.Product(stock: 5);
        var order = TestData.Order(_customerId, (product, 2));
        _orders.GetByIdAsync(order.Id, Arg.Any<CancellationToken>()).Returns(order);
        GivenProducts(product);

        var result = await _service.CancelMyOrderAsync(order.Id);

        Assert.Equal(OrderStatus.Cancelled, result.Status);
        Assert.Equal(5, product.StockQuantity);
    }

    private void GivenProducts(params Product[] products) =>
        _products.GetByIdsAsync(Arg.Any<IReadOnlyCollection<Guid>>(), Arg.Any<CancellationToken>()).Returns(products);

    private static PlaceOrderRequest Request(params (Guid ProductId, int Quantity)[] lines)
    {
        var address = TestData.Address();
        return new PlaceOrderRequest(
            lines.Select(line => new OrderLineRequest(line.ProductId, line.Quantity)).ToList(),
            new AddressDto(address.FullName, address.AddressLine, address.City, address.PostalCode, address.Country, address.Phone));
    }
}
