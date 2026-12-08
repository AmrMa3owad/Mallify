using Store.Domain.Catalog;
using Store.Domain.Common;

namespace Store.Domain.Orders;

/// <summary>A customer's purchase. Controls its own status lifecycle and stock movements.</summary>
public sealed class Order : Entity
{
    private static readonly Dictionary<OrderStatus, OrderStatus[]> AllowedTransitions = new()
    {
        [OrderStatus.Placed] = [OrderStatus.Processing, OrderStatus.Cancelled],
        [OrderStatus.Processing] = [OrderStatus.Shipped, OrderStatus.Cancelled],
        [OrderStatus.Shipped] = [OrderStatus.Delivered],
        [OrderStatus.Delivered] = [],
        [OrderStatus.Cancelled] = [],
    };

    private readonly List<OrderItem> _items = [];

    private Order()
    {
        ShippingAddress = null!;
    }

    private Order(Guid customerId, ShippingAddress shippingAddress, DateTime placedAtUtc)
    {
        CustomerId = customerId;
        ShippingAddress = shippingAddress;
        PlacedAtUtc = placedAtUtc;
        Status = OrderStatus.Placed;
    }

    public Guid CustomerId { get; private init; }

    public DateTime PlacedAtUtc { get; private init; }

    public OrderStatus Status { get; private set; }

    public ShippingAddress ShippingAddress { get; private init; }

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public decimal Total => _items.Sum(item => item.LineTotal);

    /// <summary>A customer may cancel an order until it starts being processed.</summary>
    public bool CanBeCancelledByCustomer => Status == OrderStatus.Placed;

    /// <summary>Creates an order and reserves stock for every line.</summary>
    public static Order Place(
        Guid customerId,
        ShippingAddress shippingAddress,
        IReadOnlyCollection<(Product Product, int Quantity)> lines,
        DateTime placedAtUtc)
    {
        if (lines.Count == 0)
        {
            throw new DomainException("An order must contain at least one item.");
        }

        if (lines.Select(line => line.Product.Id).Distinct().Count() != lines.Count)
        {
            throw new DomainException("Each product may appear only once per order.");
        }

        var order = new Order(customerId, shippingAddress, placedAtUtc);
        foreach (var (product, quantity) in lines)
        {
            product.RemoveStock(quantity);
            order._items.Add(new OrderItem(product.Id, product.Name, product.Price, quantity));
        }

        return order;
    }

    public bool CanMoveTo(OrderStatus next) => AllowedTransitions[Status].Contains(next);

    /// <summary>
    /// Moves the order to a new status. Cancelling returns the stock of every product supplied.
    /// </summary>
    public void ChangeStatus(OrderStatus next, IReadOnlyCollection<Product> productsInOrder)
    {
        if (!CanMoveTo(next))
        {
            throw new DomainException($"An order that is {Status} cannot be changed to {next}.");
        }

        if (next == OrderStatus.Cancelled)
        {
            RestoreStock(productsInOrder);
        }

        Status = next;
    }

    private void RestoreStock(IReadOnlyCollection<Product> products)
    {
        foreach (var item in _items)
        {
            // A product deleted from the catalog since the order was placed has no stock to return.
            products.FirstOrDefault(product => product.Id == item.ProductId)?.ReturnStock(item.Quantity);
        }
    }
}
