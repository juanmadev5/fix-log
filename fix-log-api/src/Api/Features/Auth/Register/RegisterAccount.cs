using FixLog.Api.Persistence;
using FixLog.Api.Shared.Errors;
using FixLog.Api.Shared.Http;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FixLog.Api.Features.Auth.Register;

public sealed class RegisterAccount(AppDbContext db, IValidator<RegisterRequest> validator, IOptions<BcryptSettings> bcryptSettings, ILogger<RegisterAccount> logger, JwtIssuer issuer)
{
    public async Task<RegisterResponse> ExecuteAsync(RegisterRequest dto, CancellationToken ct)
    {
        (await validator.ValidateAsync(dto, ct)).ThrowIfInvalid();
        var existing = await db.Users.AsNoTracking().FirstOrDefaultAsync(user => user.Email == dto.Email, ct);
        if (existing != null)
            throw new ConflictAppException("EMAIL_ALREADY_REGISTERED", "An account with this email already exists.");

        var user = new User
        {
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, bcryptSettings.Value.WorkFactor)
        };

        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException exception) when (exception.InnerException is Npgsql.PostgresException
        { SqlState: Npgsql.PostgresErrorCodes.UniqueViolation, ConstraintName: "ix_users_email" })
        {
            throw new ConflictAppException("EMAIL_ALREADY_REGISTERED", "An account with this email already exists.");
        }
        logger.LogInformation("User {UserId} registered", user.Id);

        var token = issuer.GenerateToken(user);

        return new RegisterResponse(token, user.Email);
    }
}
