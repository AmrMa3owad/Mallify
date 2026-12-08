using Store.Application.Common;
using Store.Domain.Orders;

namespace Store.Application.Orders;

public interface IOrderService
{
    Task<OrderDto> PlaceAsync(PlaceOrderRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderDto>> GetMyOrdersAsync(CancellationToken cancellationToken = default);

    /// <summary>Customers can read their own orders; administrators can read any order.</summary>
    Task<OrderDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<OrderDto> CancelMyOrderAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResult<OrderDto>> SearchAsync(OrderSearchQuery query, CancellationToken cancellationToken = default);

    Task<OrderDto> ChangeStatusAsync(Guid id, OrderStatus status, CancellationToken cancellationToken = default);
}
