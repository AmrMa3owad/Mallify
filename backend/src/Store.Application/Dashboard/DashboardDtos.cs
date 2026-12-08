using Store.Application.Orders;
using Store.Application.Products;

namespace Store.Application.Dashboard;

public sealed record DashboardDto(
    decimal Revenue,
    int OrderCount,
    int ProductCount,
    int CustomerCount,
    IReadOnlyList<OrderDto> RecentOrders,
    IReadOnlyList<ProductDto> LowStockProducts);
