using FixLog.Api.Features.Auth.Dtos;

namespace FixLog.Api.Features.Auth.Services;

public interface IAccessTokenService
{
    Task<AccessTokenResponse> CreateAsync(CreateAccessTokenRequest request, CancellationToken ct);
}
