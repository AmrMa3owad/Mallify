using NSubstitute;
using Store.Application.Abstractions;
using Store.Application.Auth;
using Store.Application.Common;
using Store.Domain.Users;

namespace Store.UnitTests.Application;

public sealed class AuthServiceTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly ITokenService _tokens = Substitute.For<ITokenService>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IAuthService _service;

    public AuthServiceTests()
    {
        _hasher.Hash(Arg.Any<User>(), Arg.Any<string>()).Returns("hashed");
        _tokens.CreateToken(Arg.Any<User>()).Returns(new AccessToken("token", TestData.Now.AddHours(1)));
        _service = new AuthService(_users, _hasher, _tokens, Substitute.For<ICurrentUser>(), _unitOfWork, TimeProvider.System);
    }

    [Fact]
    public async Task Register_creates_a_customer_with_a_normalized_email()
    {
        var response = await _service.RegisterAsync(new RegisterRequest("  Jane@Example.COM ", "Jane", "secret123"));

        _users.Received(1).Add(Arg.Is<User>(user =>
            user.Email == "jane@example.com" && user.Role == UserRole.Customer && user.PasswordHash == "hashed"));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        Assert.Equal("token", response.Token);
        Assert.Equal("Customer", response.User.Role);
    }

    [Fact]
    public async Task Register_rejects_an_email_that_is_already_used()
    {
        _users.EmailExistsAsync("jane@example.com", Arg.Any<CancellationToken>()).Returns(true);

        await Assert.ThrowsAsync<ConflictException>(() =>
            _service.RegisterAsync(new RegisterRequest("jane@example.com", "Jane", "secret123")));
        _users.DidNotReceive().Add(Arg.Any<User>());
    }

    [Fact]
    public async Task Login_fails_with_a_wrong_password()
    {
        var user = new User("jane@example.com", "Jane", UserRole.Customer, TestData.Now);
        _users.GetByEmailAsync("jane@example.com", Arg.Any<CancellationToken>()).Returns(user);
        _hasher.Verify(user, "wrong").Returns(false);

        await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            _service.LoginAsync(new LoginRequest("jane@example.com", "wrong")));
    }

    [Fact]
    public async Task Login_fails_for_an_unknown_email()
    {
        await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            _service.LoginAsync(new LoginRequest("nobody@example.com", "whatever")));
    }
}
