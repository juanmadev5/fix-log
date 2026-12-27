using FixLog.Api.Configuration;
using FixLog.Api.Features.Auth.Services;
using Microsoft.Extensions.Options;

namespace FixLog.Api.Infrastructure.Authentication;

public sealed class BcryptPasswordHasher(IOptions<BcryptOptions> bcryptOptions) : IPasswordHasher
{
    public string Hash(string password) =>
        BCrypt.Net.BCrypt.HashPassword(password, bcryptOptions.Value.WorkFactor);

    public bool Verify(string password, string passwordHash) =>
        BCrypt.Net.BCrypt.Verify(password, passwordHash);
}
