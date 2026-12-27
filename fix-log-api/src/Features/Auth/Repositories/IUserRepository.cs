using FixLog.Api.Features.Auth.Domain;

namespace FixLog.Api.Features.Auth.Repositories;

public interface IUserRepository
{
    Task<User?> FindAsync(int userId, CancellationToken ct);

    Task<User?> FindByEmailAsync(string email, CancellationToken ct);

    /// <exception cref="EmailAlreadyRegisteredException">Another user already has this email.</exception>
    Task AddAsync(User user, CancellationToken ct);
}
