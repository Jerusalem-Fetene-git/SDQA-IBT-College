using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SelamLibrary.Api.Common;
using SelamLibrary.Api.Dtos;
using SelamLibrary.Api.Services;

namespace SelamLibrary.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/auth")]
[Tags("Auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth)
    {
        _auth = auth;
    }

    /// <summary>Registers a new library member account.</summary>
    /// <response code="201">Account created and JWT token pair issued.</response>
    /// <response code="400">Invalid registration payload.</response>
    /// <response code="409">Phone number is already registered.</response>
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthDto>> Register([FromBody] RegisterRequest req, CancellationToken ct)
    {
        var result = await _auth.RegisterAsync(req, ct);
        if (!result.IsSuccess) return this.ToErrorResponse(result.Error!);
        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    /// <summary>Authenticates a member or librarian and issues a JWT pair.</summary>
    /// <response code="200">Authentication succeeded.</response>
    /// <response code="400">Missing or malformed credentials.</response>
    /// <response code="401">Invalid phone or password.</response>
    /// <response code="429">Login rate limit exceeded.</response>
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<AuthDto>> Login([FromBody] LoginRequest req, CancellationToken ct)
    {
        var result = await _auth.LoginAsync(req, ct);
        return this.ToResponse(result);
    }

    /// <summary>Rotates a valid refresh token for a new access and refresh token pair.</summary>
    /// <response code="200">New token pair issued.</response>
    /// <response code="401">Refresh token is invalid, revoked, or expired.</response>
    [AllowAnonymous]
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthDto>> Refresh([FromBody] RefreshRequest req, CancellationToken ct)
    {
        var result = await _auth.RefreshAsync(req.RefreshToken, ct);
        return this.ToResponse(result);
    }

    /// <summary>Revokes the caller's refresh token.</summary>
    /// <response code="204">Refresh token revoked.</response>
    /// <response code="401">Missing or invalid access token.</response>
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest req, CancellationToken ct)
    {
        await _auth.LogoutAsync(req.RefreshToken, this.CurrentUserId(), ct);
        return NoContent();
    }
}