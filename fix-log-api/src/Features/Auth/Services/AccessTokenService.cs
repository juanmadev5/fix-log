using FixLog.Api.Features.Auth.Domain;
using FixLog.Api.Features.Auth.Dtos;
using FixLog.Api.Features.Auth.Repositories;

namespace FixLog.Api.Features.Auth.Services;

public sealed class AccessTokenService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IAccessTokenIssuer accessTokenIssuer) : IAccessTokenService
{
    public async Task<AccessTokenResponse> CreateAsync(CreateAccessTokenRequest request, CancellationToken ct)
    {
        var user = await userRepository.FindByEmailAsync(request.Email, ct) ?? throw new InvalidCredentialsException();
        if (!passwordHasher.Verify(request.Password, user.PasswordHash)) throw new InvalidCredentialsException();

        return new AccessTokenResponse(accessTokenIssuer.Issue(user), user.Email);
    }
}
