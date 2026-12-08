using Microsoft.EntityFrameworkCore;
using Store.Application.Abstractions;
using Store.Domain.Users;

namespace Store.Infrastructure.Persistence.Repositories;

internal sealed class UserRepository(StoreDbContext context) : IUserRepository
{
    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Users.FirstOrDefaultAsync(user => user.Id == id, cancellationToken);

    public Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken) =>
        context.Users.FirstOrDefaultAsync(user => user.Email == normalizedEmail, cancellationToken);

    public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken) =>
        context.Users.AnyAsync(user => user.Email == normalizedEmail, cancellationToken);

    public Task<int> CountByRoleAsync(UserRole role, CancellationToken cancellationToken) =>
        context.Users.CountAsync(user => user.Role == role, cancellationToken);

    public void Add(User user) => context.Users.Add(user);
}
