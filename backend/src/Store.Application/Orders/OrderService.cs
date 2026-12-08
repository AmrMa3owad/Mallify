using Store.Application.Abstractions;
using Store.Application.Common;
using Store.Domain.Catalog;
using Store.Domain.Common;
using Store.Domain.Orders;

namespace Store.Application.Orders;

internal sealed class OrderService(
    IOrderRepository orders,
    IProductRepository products,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IOrderService
{
    public async Task<OrderDto> PlaceAsync(PlaceOrderRequest request, CancellationToken cancellationToken)
    {
        var customerId = currentUser.RequireUserId();
        var lines = await LoadOrderLinesAsync(request.Items, cancellationToken);

        var order = Order.Place(
            customerId,
            request.ShippingAddress.ToDomain(),
            lines,
            timeProvider.GetUtcNow().UtcDateTime);

        orders.Add(order);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return order.ToDto();
    }

    public async Task<IReadOnlyList<OrderDto>> GetMyOrdersAsync(CancellationToken cancellationToken)
    {
        var customerOrders = await orders.GetForCustomerAsync(currentUser.RequireUserId(), cancellationToken);
        return customerOrders.Select(order => order.ToDto()).ToList();
    }

    public async Task<OrderDto> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        (await GetAccessibleOrderAsync(id, cancellationToken)).ToDto();

    public async Task<OrderDto> CancelMyOrderAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await GetAccessibleOrderAsync(id, cancellationToken);
        if (!order.CanBeCancelledByCustomer)
        {
            throw new DomainException(order.Status == OrderStatus.Cancelled
                ? "This order has already been cancelled."
                : "This order is already being processed and can no longer be cancelled.");
        }

        return await ApplyStatusAsync(order, OrderStatus.Cancelled, cancellationToken);
    }

    public async Task<PagedResult<OrderDto>> SearchAsync(OrderSearchQuery query, CancellationToken cancellationToken)
    {
        var page = await orders.SearchAsync(query, cancellationToken);
        return page.Map(order => order.ToDto());
    }

    public async Task<OrderDto> ChangeStatusAsync(Guid id, OrderStatus status, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Order", id);
        return await ApplyStatusAsync(order, status, cancellationToken);
    }

    private async Task<OrderDto> ApplyStatusAsync(Order order, OrderStatus status, CancellationToken cancellationToken)
    {
        var productIds = order.Items.Select(item => item.ProductId).ToList();
        var productsInOrder = await products.GetByIdsAsync(productIds, cancellationToken);

        order.ChangeStatus(status, productsInOrder);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return order.ToDto();
    }

    /// <summary>Returns the order if the caller owns it or is an administrator; otherwise reports it as missing.</summary>
    private async Task<Order> GetAccessibleOrderAsync(Guid id, CancellationToken cancellationToken)
    {
        var callerId = currentUser.RequireUserId();
        var order = await orders.GetByIdAsync(id, cancellationToken);
        if (order is null || (order.CustomerId != callerId && !currentUser.IsAdmin))
        {
            throw new NotFoundException("Order", id);
        }

        return order;
    }

    private async Task<List<(Product Product, int Quantity)>> LoadOrderLinesAsync(
        IReadOnlyList<OrderLineRequest> requestedLines,
        CancellationToken cancellationToken)
    {
        var ids = requestedLines.Select(line => line.ProductId).Distinct().ToList();
        var found = (await products.GetByIdsAsync(ids, cancellationToken)).ToDictionary(product => product.Id);

        return requestedLines
            .Select(line => found.TryGetValue(line.ProductId, out var product)
                ? (product, line.Quantity)
                : throw new NotFoundException("Product", line.ProductId))
            .ToList();
    }
}
