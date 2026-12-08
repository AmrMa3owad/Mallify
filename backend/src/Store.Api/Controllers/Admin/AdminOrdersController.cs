using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.Api.Security;
using Store.Application.Common;
using Store.Application.Orders;

namespace Store.Api.Controllers.Admin;

[Authorize(Policy = AuthPolicies.Admin)]
[ApiController]
[Route("api/admin/orders")]
public sealed class AdminOrdersController(IOrderService orderService) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<OrderDto>> Search([FromQuery] OrderSearchQuery query, CancellationToken cancellationToken) =>
        orderService.SearchAsync(query, cancellationToken);

    [HttpPatch("{id:guid}/status")]
    public Task<OrderDto> ChangeStatus(Guid id, UpdateOrderStatusRequest request, CancellationToken cancellationToken) =>
        orderService.ChangeStatusAsync(id, request.Status, cancellationToken);
}
