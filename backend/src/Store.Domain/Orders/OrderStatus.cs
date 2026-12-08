namespace Store.Domain.Orders;

public enum OrderStatus
{
    Placed = 0,
    Processing = 1,
    Shipped = 2,
    Delivered = 3,
    Cancelled = 4,
}
