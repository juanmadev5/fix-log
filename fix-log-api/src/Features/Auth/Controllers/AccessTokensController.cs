using FixLog.Api.Composition;
using FixLog.Api.Features.Auth.Dtos;
using FixLog.Api.Features.Auth.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FixLog.Api.Features.Auth.Controllers;

/// <summary>Access tokens that authenticate a user.</summary>
[ApiController]
[Route("api/v1/access-tokens")]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public sealed class AccessTokensController(IAccessTokenService accessTokenService) : ControllerBase
{
    /// <summary>Logs a user in and returns a signed JWT, which the API does not store.</summary>
    [HttpPost("")]
    [EnableRateLimiting(RateLimitingRegistration.AccessTokensPolicy)]
    [ProducesResponseType(typeof(AccessTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Create(CreateAccessTokenRequest request, CancellationToken ct) =>
        Ok(await accessTokenService.CreateAsync(request, ct));
}
