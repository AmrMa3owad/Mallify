using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.Application.Orders;

namespace Store.Api.Controllers;

/// <summary>Orders of the signed-in customer.</summary>
[Authorize]
[ApiController]
[Route("api/orders")]
public sealed class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Place(PlaceOrderRequest request, CancellationToken cancellationToken)
    {
        var order = await orderService.PlaceAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpGet]
    public Task<IReadOnlyList<OrderDto>> GetMine(CancellationToken cancellationToken) =>
        orderService.GetMyOrdersAsync(cancellationToken);

    [HttpGet("{id:guid}")]
    public Task<OrderDto> GetById(Guid id, CancellationToken cancellationToken) =>
        orderService.GetByIdAsync(id, cancellationToken);

    [HttpPost("{id:guid}/cancel")]
    public Task<OrderDto> Cancel(Guid id, CancellationToken cancellationToken) =>
        orderService.CancelMyOrderAsync(id, cancellationToken);
}
