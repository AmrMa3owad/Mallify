using Microsoft.AspNetCore.Identity;
using Store.Domain.Users;
using IPasswordHasher = Store.Application.Abstractions.IPasswordHasher;

namespace Store.Infrastructure.Security;

/// <summary>Adapts ASP.NET Core Identity's PBKDF2 hasher to the application's abstraction.</summary>
internal sealed class PasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<User> _inner = new();

    public string Hash(User user, string password) => _inner.HashPassword(user, password);

    public bool Verify(User user, string password) =>
        _inner.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;
}
