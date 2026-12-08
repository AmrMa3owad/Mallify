using Store.Domain.Common;

namespace Store.Domain.Orders;

/// <summary>
/// One line of an order. Name and price are copied from the product when the order is placed,
/// so later catalog changes never alter order history.
/// </summary>
public sealed class OrderItem : Entity
{
    private OrderItem()
    {
        ProductName = string.Empty;
    }

    internal OrderItem(Guid productId, string productName, decimal unitPrice, int quantity)
    {
        ProductId = productId;
        ProductName = productName;
        UnitPrice = Guard.Positive(unitPrice, "Unit price");
        Quantity = Guard.Positive(quantity, "Quantity");
    }

    public Guid ProductId { get; private init; }

    public string ProductName { get; private init; }

    public decimal UnitPrice { get; private init; }

    public int Quantity { get; private init; }

    public decimal LineTotal => UnitPrice * Quantity;
}
