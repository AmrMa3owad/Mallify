using Store.Application.Abstractions;
using Store.Application.Common;
using Store.Domain.Users;

namespace Store.Application.Auth;

internal sealed class AuthService(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var email = User.NormalizeEmail(request.Email);
        if (await users.EmailExistsAsync(email, cancellationToken))
        {
            throw new ConflictException("An account with this email already exists.");
        }

        var user = new User(email, request.FullName, UserRole.Customer, timeProvider.GetUtcNow().UtcDateTime);
        user.SetPasswordHash(passwordHasher.Hash(user, request.Password));
        users.Add(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return CreateResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await users.GetByEmailAsync(User.NormalizeEmail(request.Email), cancellationToken);
        if (user is null || !passwordHasher.Verify(user, request.Password))
        {
            throw new InvalidCredentialsException();
        }

        return CreateResponse(user);
    }

    public async Task<UserDto> GetCurrentUserAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.RequireUserId();
        var user = await users.GetByIdAsync(userId, cancellationToken) ?? throw new UnauthenticatedException();
        return user.ToDto();
    }

    private AuthResponse CreateResponse(User user)
    {
        var token = tokenService.CreateToken(user);
        return new AuthResponse(token.Token, token.ExpiresAtUtc, user.ToDto());
    }
}
