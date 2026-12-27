using FixLog.Api.Features.Auth.Domain;
using FixLog.Api.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FixLog.Api.Features.Auth.Repositories;

public sealed class UserRepository(AppDbContext dbContext) : IUserRepository
{
    private const string EmailIndexName = "ix_users_email";

    public Task<User?> FindAsync(int userId, CancellationToken ct) =>
        dbContext.Users.AsNoTracking().FirstOrDefaultAsync(user => user.Id == userId, ct);

    public Task<User?> FindByEmailAsync(string email, CancellationToken ct) =>
        dbContext.Users.AsNoTracking().FirstOrDefaultAsync(user => user.Email == email, ct);

    public async Task AddAsync(User user, CancellationToken ct)
    {
        dbContext.Users.Add(user);
        try
        {
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: EmailIndexName
        })
        {
            throw new EmailAlreadyRegisteredException();
        }
    }
}
