using System.Security.Claims;
using Store.Application.Abstractions;
using Store.Domain.Users;
using Store.Infrastructure.Security;

namespace Store.Api.Security;

/// <summary>Reads the signed-in user from the access token of the current HTTP request.</summary>
internal sealed class HttpCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public Guid? UserId =>
        Guid.TryParse(Principal?.FindFirstValue(StoreClaimTypes.UserId), out var id) ? id : null;

    public bool IsAdmin => Principal?.IsInRole(nameof(UserRole.Admin)) ?? false;
}
