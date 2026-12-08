using Store.Domain.Common;

namespace Store.Domain.Users;

/// <summary>A person who can sign in: a shopper or a store administrator.</summary>
public sealed class User : Entity
{
    public const int EmailMaxLength = 256;
    public const int FullNameMaxLength = 100;

    private User()
    {
        Email = string.Empty;
        FullName = string.Empty;
        PasswordHash = string.Empty;
    }

    public User(string email, string fullName, UserRole role, DateTime createdAtUtc)
    {
        Email = NormalizeEmail(email);
        FullName = Guard.NotEmpty(fullName, "Full name", FullNameMaxLength);
        Role = role;
        CreatedAtUtc = createdAtUtc;
        PasswordHash = string.Empty;
    }

    public string Email { get; private set; }

    public string FullName { get; private set; }

    public string PasswordHash { get; private set; }

    public UserRole Role { get; private set; }

    public DateTime CreatedAtUtc { get; private init; }

    public bool IsAdmin => Role == UserRole.Admin;

    public void SetPasswordHash(string passwordHash) =>
        PasswordHash = string.IsNullOrWhiteSpace(passwordHash)
            ? throw new DomainException("Password hash is required.")
            : passwordHash;

    /// <summary>Emails are compared case-insensitively, so they are always stored in lower case.</summary>
    public static string NormalizeEmail(string email) =>
        Guard.NotEmpty(email, "Email", EmailMaxLength).ToLowerInvariant();
}
