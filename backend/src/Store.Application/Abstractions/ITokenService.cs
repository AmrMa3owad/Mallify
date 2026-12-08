using Store.Domain.Users;

namespace Store.Application.Abstractions;

/// <summary>A signed token that proves who the caller is, plus when it stops being valid.</summary>
public sealed record AccessToken(string Token, DateTime ExpiresAtUtc);

public interface ITokenService
{
    AccessToken CreateToken(User user);
}
