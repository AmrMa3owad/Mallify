using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.Api.Security;
using Store.Application.Dashboard;

namespace Store.Api.Controllers.Admin;

[Authorize(Policy = AuthPolicies.Admin)]
[ApiController]
[Route("api/admin/dashboard")]
public sealed class AdminDashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet]
    public Task<DashboardDto> Get(CancellationToken cancellationToken) => dashboardService.GetAsync(cancellationToken);
}
