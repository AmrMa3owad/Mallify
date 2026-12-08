using Store.Application.Common;
using Store.Application.Orders;
using Store.Domain.Orders;

namespace Store.Application.Abstractions;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Order>> GetForCustomerAsync(Guid customerId, CancellationToken cancellationToken);

    Task<PagedResult<Order>> SearchAsync(OrderSearchQuery query, CancellationToken cancellationToken);

    Task<IReadOnlyList<Order>> GetRecentAsync(int take, CancellationToken cancellationToken);

    /// <summary>Number of orders and their combined value, ignoring cancelled orders.</summary>
    Task<(int OrderCount, decimal Revenue)> GetSalesSummaryAsync(CancellationToken cancellationToken);

    void Add(Order order);
}
