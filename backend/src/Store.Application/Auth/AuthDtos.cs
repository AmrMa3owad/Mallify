using System.ComponentModel.DataAnnotations;
using Store.Domain.Users;

namespace Store.Application.Auth;

public sealed record RegisterRequest(
    [Required, EmailAddress, MaxLength(User.EmailMaxLength)] string Email,
    [Required, MaxLength(User.FullNameMaxLength)] string FullName,
    [Required, MinLength(8), MaxLength(100)] string Password);

public sealed record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public sealed record UserDto(Guid Id, string Email, string FullName, string Role);

public sealed record AuthResponse(string Token, DateTime ExpiresAtUtc, UserDto User);

internal static class UserMappings
{
    public static UserDto ToDto(this User user) => new(user.Id, user.Email, user.FullName, user.Role.ToString());
}
