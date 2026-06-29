using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolAttendance.Application.Contracts.Auth;
using SchoolAttendance.Application.Features.Auth.Commands.Login;
using SchoolAttendance.Application.Features.Auth.Commands.Logout;
using SchoolAttendance.Application.Features.Auth.Commands.RefreshToken;

namespace SchoolAttendance.API.Controllers.v1;

/// <summary>
/// Handles authentication: login, token refresh, and logout.
/// </summary>
public sealed class AuthController : ApiControllerBase
{
    /// <summary>Authenticates a user and returns JWT access + refresh tokens.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var result = await Mediator.Send(new LoginCommand(request.Email, request.Password), ct);
        return OkResponse(result, "Login successful.");
    }

    /// <summary>Rotates a refresh token and returns a new access + refresh token pair.</summary>
    [HttpPost("refresh-token")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RefreshTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request, CancellationToken ct)
    {
        var result = await Mediator.Send(new RefreshTokenCommand(request.RefreshToken), ct);
        return OkResponse(result);
    }

    /// <summary>Revokes the given refresh token (logout from current device).</summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest request, CancellationToken ct)
    {
        await Mediator.Send(new LogoutCommand(request.RefreshToken), ct);
        return NoContentResponse();
    }
}
