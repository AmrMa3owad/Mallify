using Microsoft.EntityFrameworkCore;
using Store.Application.Abstractions;
using Store.Application.Common;
using Store.Application.Orders;
using Store.Domain.Orders;

namespace Store.Infrastructure.Persistence.Repositories;

internal sealed class OrderRepository(StoreDbContext context) : IOrderRepository
{
    private IQueryable<Order> OrdersWithItems => context.Orders.Include(order => order.Items);

    public Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        OrdersWithItems.FirstOrDefaultAsync(order => order.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Order>> GetForCustomerAsync(Guid customerId, CancellationToken cancellationToken) =>
        await OrdersWithItems
            .AsNoTracking()
            .Where(order => order.CustomerId == customerId)
            .OrderByDescending(order => order.PlacedAtUtc)
            .ToListAsync(cancellationToken);

    public Task<PagedResult<Order>> SearchAsync(OrderSearchQuery query, CancellationToken cancellationToken)
    {
        var orders = OrdersWithItems.AsNoTracking();
        if (query.Status is { } status)
        {
            orders = orders.Where(order => order.Status == status);
        }

        return orders
            .OrderByDescending(order => order.PlacedAtUtc)
            .ToPagedResultAsync(query.Page, query.PageSize, cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetRecentAsync(int take, CancellationToken cancellationToken) =>
        await OrdersWithItems
            .AsNoTracking()
            .OrderByDescending(order => order.PlacedAtUtc)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<(int OrderCount, decimal Revenue)> GetSalesSummaryAsync(CancellationToken cancellationToken)
    {
        var activeOrders = context.Orders.Where(order => order.Status != OrderStatus.Cancelled);
        var orderCount = await activeOrders.CountAsync(cancellationToken);

        // Money is stored as converted cents, so the total is added up in memory from the item lines.
        var lines = await activeOrders
            .SelectMany(order => order.Items)
            .Select(item => new { item.UnitPrice, item.Quantity })
            .ToListAsync(cancellationToken);

        return (orderCount, lines.Sum(line => line.UnitPrice * line.Quantity));
    }

    public void Add(Order order) => context.Orders.Add(order);
}
