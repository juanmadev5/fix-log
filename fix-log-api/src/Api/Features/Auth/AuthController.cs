using FixLog.Api.Features.Auth.Login;
using FixLog.Api.Features.Auth.Register;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FixLog.Api.Features.Auth;

/// <summary>Registration and login for the authenticated user account.</summary>
[Route("api/v1/auth")]
[ProducesResponseType(StatusCodes.Status429TooManyRequests)]
[ApiController]
[EnableRateLimiting("auth")]
public class AuthController(
    RegisterAccount registerOperation,
    LoginAccount loginOperation) : ControllerBase
{

    /// <summary>Creates a new user account.</summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterRequest dto, CancellationToken ct)
    {
        var result = await registerOperation.ExecuteAsync(dto, ct);
        return Ok(result);
    }

    /// <summary>Authenticates a user and issues a JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginRequest dto, CancellationToken ct)
    {
        var result = await loginOperation.ExecuteAsync(dto, ct);
        return Ok(result);
    }
}
