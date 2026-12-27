using FixLog.Api.Composition;
using FixLog.Api.Features.Auth.Dtos;
using FixLog.Api.Features.Auth.Services;
using FixLog.Api.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FixLog.Api.Features.Auth.Controllers;

/// <summary>User accounts.</summary>
[ApiController]
[Route("api/v1/users")]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public sealed class UsersController(IUserService userService, ICurrentUser currentUser) : ControllerBase
{
    /// <summary>Registers a user account.</summary>
    [HttpPost("")]
    [EnableRateLimiting(RateLimitingRegistration.UsersPolicy)]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Create(CreateUserRequest request, CancellationToken ct)
    {
        var user = await userService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    /// <summary>Gets the authenticated user's own account.</summary>
    [HttpGet("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
        Ok(await userService.GetAsync(id, currentUser.Id, ct));
}
