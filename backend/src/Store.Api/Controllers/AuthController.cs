using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Store.Api.Extensions;
using Store.Application.Auth;
using Store.Domain.Users;
using Store.Infrastructure.Persistence.Seeding;

namespace Store.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    public sealed record DemoAccount(string Role, string Email, string Password);

    [HttpPost("register")]
    [EnableRateLimiting(ServiceCollectionExtensions.AuthRateLimitPolicy)]
    public Task<AuthResponse> Register(RegisterRequest request, CancellationToken cancellationToken) =>
        authService.RegisterAsync(request, cancellationToken);

    [HttpPost("login")]
    [EnableRateLimiting(ServiceCollectionExtensions.AuthRateLimitPolicy)]
    public Task<AuthResponse> Login(LoginRequest request, CancellationToken cancellationToken) =>
        authService.LoginAsync(request, cancellationToken);

    [Authorize]
    [HttpGet("me")]
    public Task<UserDto> Me(CancellationToken cancellationToken) => authService.GetCurrentUserAsync(cancellationToken);

    /// <summary>Sign-in details for the seeded demo accounts, or an empty list when they are not meant to be shown.</summary>
    [HttpGet("demo-accounts")]
    public IEnumerable<DemoAccount> DemoAccounts([FromServices] IOptions<SeedOptions> seed)
    {
        var options = seed.Value;
        if (!options.ShowDemoAccounts)
        {
            return [];
        }

        (UserRole Role, SeedAccount? Account)[] accounts =
            [(UserRole.Customer, options.DemoCustomer), (UserRole.Admin, options.Admin)];

        return accounts
            .Where(entry => entry.Account is { IsConfigured: true })
            .Select(entry => new DemoAccount(entry.Role.ToString(), entry.Account!.Email, entry.Account.Password));
    }
}
