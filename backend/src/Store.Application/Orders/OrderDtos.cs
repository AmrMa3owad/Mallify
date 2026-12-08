using System.ComponentModel.DataAnnotations;
using Store.Domain.Orders;

namespace Store.Application.Orders;

public sealed record AddressDto(
    [Required, MaxLength(ShippingAddress.FieldMaxLength)] string FullName,
    [Required, MaxLength(ShippingAddress.FieldMaxLength)] string AddressLine,
    [Required, MaxLength(ShippingAddress.FieldMaxLength)] string City,
    [Required, MaxLength(ShippingAddress.FieldMaxLength)] string PostalCode,
    [Required, MaxLength(ShippingAddress.FieldMaxLength)] string Country,
    [Required, MaxLength(ShippingAddress.FieldMaxLength)] string Phone);

public sealed record OrderLineRequest(Guid ProductId, [Range(1, 100)] int Quantity);

public sealed record PlaceOrderRequest(
    [Required, MinLength(1), MaxLength(50)] IReadOnlyList<OrderLineRequest> Items,
    [Required] AddressDto ShippingAddress);

public sealed record UpdateOrderStatusRequest([EnumDataType(typeof(OrderStatus))] OrderStatus Status);

public sealed record OrderItemDto(Guid ProductId, string ProductName, decimal UnitPrice, int Quantity, decimal LineTotal);

public sealed record OrderDto(
    Guid Id,
    Guid CustomerId,
    DateTime PlacedAtUtc,
    OrderStatus Status,
    decimal Total,
    bool CanCancel,
    AddressDto ShippingAddress,
    IReadOnlyList<OrderItemDto> Items);

/// <summary>Paging and filtering for the administrator's order list.</summary>
public sealed record OrderSearchQuery
{
    public OrderStatus? Status { get; init; }

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;
}

internal static class OrderMappings
{
    public static OrderDto ToDto(this Order order) => new(
        order.Id,
        order.CustomerId,
        order.PlacedAtUtc,
        order.Status,
        order.Total,
        order.CanBeCancelledByCustomer,
        order.ShippingAddress.ToDto(),
        order.Items
            .Select(item => new OrderItemDto(item.ProductId, item.ProductName, item.UnitPrice, item.Quantity, item.LineTotal))
            .ToList());

    public static AddressDto ToDto(this ShippingAddress address) => new(
        address.FullName, address.AddressLine, address.City, address.PostalCode, address.Country, address.Phone);

    public static ShippingAddress ToDomain(this AddressDto address) => new(
        address.FullName, address.AddressLine, address.City, address.PostalCode, address.Country, address.Phone);
}
