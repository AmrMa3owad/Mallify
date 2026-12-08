using System.Net;
using System.Net.Http.Json;
using Store.Application.Common;
using Store.Application.Orders;
using Store.Application.Products;
using Store.Domain.Orders;

namespace Store.IntegrationTests;

public sealed class OrderTests(StoreApiFactory factory) : IClassFixture<StoreApiFactory>
{
    private static readonly AddressDto Address = new("Jane Doe", "1 Main Street", "Springfield", "12345", "USA", "+1 555 0100");

    [Fact]
    public async Task Placing_an_order_requires_sign_in()
    {
        var response = await factory.CreateClient().PostAsJsonAsync("/api/orders", new PlaceOrderRequest([], Address));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Customer_places_an_order_and_stock_is_reserved()
    {
        var customer = await factory.SignInAsNewCustomerAsync();
        var product = await GetProductInStockAsync(customer);

        var order = await PlaceOrderAsync(customer, product.Id, quantity: 2);
        var after = await (await customer.GetAsync($"/api/products/{product.Id}")).ReadAsync<ProductDto>();
        var myOrders = await (await customer.GetAsync("/api/orders")).ReadAsync<List<OrderDto>>();

        Assert.Equal(OrderStatus.Placed, order.Status);
        Assert.Equal(product.Price * 2, order.Total);
        Assert.Equal(product.StockQuantity - 2, after.StockQuantity);
        Assert.Contains(myOrders, mine => mine.Id == order.Id);
    }

    [Fact]
    public async Task Customers_cannot_see_each_others_orders()
    {
        var alice = await factory.SignInAsNewCustomerAsync();
        var bob = await factory.SignInAsNewCustomerAsync();
        var order = await PlaceOrderAsync(alice, (await GetProductInStockAsync(alice)).Id, quantity: 1);

        var response = await bob.GetAsync($"/api/orders/{order.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Ordering_more_than_is_in_stock_is_rejected()
    {
        var customer = await factory.SignInAsNewCustomerAsync();
        var product = await GetProductInStockAsync(customer);

        var response = await customer.PostAsJsonAsync("/api/orders",
            new PlaceOrderRequest([new OrderLineRequest(product.Id, product.StockQuantity + 1)], Address));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Administrator_moves_an_order_through_its_lifecycle()
    {
        var customer = await factory.SignInAsNewCustomerAsync();
        var admin = await factory.SignInAsAdminAsync();
        var order = await PlaceOrderAsync(customer, (await GetProductInStockAsync(customer)).Id, quantity: 1);

        var processing = await ChangeStatusAsync(admin, order.Id, OrderStatus.Processing);
        var invalid = await admin.PatchAsJsonAsync($"/api/admin/orders/{order.Id}/status",
            new UpdateOrderStatusRequest(OrderStatus.Delivered), ApiClient.Json);
        var cancelByCustomer = await customer.PostAsync($"/api/orders/{order.Id}/cancel", null);
        var all = await (await admin.GetAsync("/api/admin/orders?status=Processing")).ReadAsync<PagedResult<OrderDto>>();

        Assert.Equal(OrderStatus.Processing, processing.Status);
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, cancelByCustomer.StatusCode);
        Assert.Contains(all.Items, listed => listed.Id == order.Id);
    }

    [Fact]
    public async Task Customer_cancels_a_new_order_and_stock_is_returned()
    {
        var customer = await factory.SignInAsNewCustomerAsync();
        var product = await GetProductInStockAsync(customer);
        var order = await PlaceOrderAsync(customer, product.Id, quantity: 1);

        var cancelled = await (await customer.PostAsync($"/api/orders/{order.Id}/cancel", null)).ReadAsync<OrderDto>();
        var after = await (await customer.GetAsync($"/api/products/{product.Id}")).ReadAsync<ProductDto>();

        Assert.Equal(OrderStatus.Cancelled, cancelled.Status);
        Assert.Equal(product.StockQuantity, after.StockQuantity);
    }

    private static async Task<ProductDto> GetProductInStockAsync(HttpClient client)
    {
        var page = await (await client.GetAsync("/api/products?inStockOnly=true&sort=Name&pageSize=100"))
            .ReadAsync<PagedResult<ProductDto>>();
        return page.Items.First(product => product.StockQuantity >= 10);
    }

    private static async Task<OrderDto> PlaceOrderAsync(HttpClient client, Guid productId, int quantity)
    {
        var request = new PlaceOrderRequest([new OrderLineRequest(productId, quantity)], Address);
        return await (await client.PostAsJsonAsync("/api/orders", request)).ReadAsync<OrderDto>();
    }

    private static async Task<OrderDto> ChangeStatusAsync(HttpClient admin, Guid orderId, OrderStatus status)
    {
        var response = await admin.PatchAsJsonAsync(
            $"/api/admin/orders/{orderId}/status", new UpdateOrderStatusRequest(status), ApiClient.Json);
        return await response.ReadAsync<OrderDto>();
    }
}
