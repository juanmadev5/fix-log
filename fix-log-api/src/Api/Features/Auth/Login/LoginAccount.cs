using FixLog.Api.Persistence;
using FixLog.Api.Shared.Errors;
using FixLog.Api.Shared.Http;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace FixLog.Api.Features.Auth.Login;

public sealed class LoginAccount(AppDbContext db, IValidator<LoginRequest> validator, ILogger<LoginAccount> logger, JwtIssuer issuer)
{
    public async Task<LoginResponse> ExecuteAsync(LoginRequest dto, CancellationToken ct)
    {
        (await validator.ValidateAsync(dto, ct)).ThrowIfInvalid();
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(user => user.Email == dto.Email, ct);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            logger.LogWarning("Failed login attempt for {Email}", dto.Email);
            throw new InvalidCredentialsException();
        }

        var token = issuer.GenerateToken(user);
        logger.LogInformation("User {UserId} logged in", user.Id);

        return new LoginResponse(token, user.Email);
    }
}
