using Store.Domain.Catalog;
using Store.Domain.Orders;

namespace Store.UnitTests;

/// <summary>Builders for valid domain objects, so each test only spells out what it cares about.</summary>
internal static class TestData
{
    public static readonly DateTime Now = new(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc);

    public static Product Product(decimal price = 10m, int stock = 10, string name = "Test product") =>
        new(new ProductDetails(name, "A product used in tests.", price, ImageUrl: null, Guid.NewGuid()), stock, Now);

    public static ShippingAddress Address() =>
        new("Jane Doe", "1 Main Street", "Springfield", "12345", "USA", "+1 555 0100");

    public static Order Order(Guid customerId, params (Product Product, int Quantity)[] lines) =>
        global::Store.Domain.Orders.Order.Place(customerId, Address(), lines, Now);
}
