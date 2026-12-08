using Store.Application.Abstractions;

namespace Store.Application.Common;

internal static class CurrentUserExtensions
{
    public static Guid RequireUserId(this ICurrentUser currentUser) =>
        currentUser.UserId ?? throw new UnauthenticatedException();
}
