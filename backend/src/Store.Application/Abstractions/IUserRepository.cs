using Store.Domain.Users;

namespace Store.Application.Abstractions;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken);

    Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken);

    Task<int> CountByRoleAsync(UserRole role, CancellationToken cancellationToken);

    void Add(User user);
}
