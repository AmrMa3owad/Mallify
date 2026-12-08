using Store.Application.Abstractions;
using Store.Application.Orders;
using Store.Application.Products;
using Store.Domain.Users;

namespace Store.Application.Dashboard;

internal sealed class DashboardService(
    IOrderRepository orders,
    IProductRepository products,
    IUserRepository users) : IDashboardService
{
    private const int RecentOrderCount = 5;
    private const int LowStockThreshold = 5;
    private const int LowStockListSize = 5;

    public async Task<DashboardDto> GetAsync(CancellationToken cancellationToken)
    {
        // Queries run one after another because they share a single database context.
        var (orderCount, revenue) = await orders.GetSalesSummaryAsync(cancellationToken);
        var productCount = await products.CountAsync(cancellationToken);
        var customerCount = await users.CountByRoleAsync(UserRole.Customer, cancellationToken);
        var recentOrders = await orders.GetRecentAsync(RecentOrderCount, cancellationToken);
        var lowStock = await products.GetLowStockAsync(LowStockThreshold, LowStockListSize, cancellationToken);

        return new DashboardDto(
            revenue,
            orderCount,
            productCount,
            customerCount,
            recentOrders.Select(order => order.ToDto()).ToList(),
            lowStock.Select(product => product.ToDto()).ToList());
    }
}
