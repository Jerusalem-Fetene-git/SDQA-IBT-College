using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("auth")]
public class AuthController : ControllerBase
{
    private readonly InMemoryStore _store;
    private readonly IPasswordHasher<AppUser> _hasher;
    private readonly IConfiguration _config;

    public AuthController(
        InMemoryStore store,
        IPasswordHasher<AppUser> hasher,
        IConfiguration config)
    {
        _store = store;
        _hasher = hasher;
        _config = config;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public ActionResult<UserProfileDto> Register([FromBody] RegisterRequest req)
    {
        if (_store.Users.Any(u => u.Email.Equals(req.Email, StringComparison.OrdinalIgnoreCase)))
            return Conflict(new { title = "Registration failed.", status = 409, traceId = HttpContext.TraceIdentifier });

        var user = new AppUser
        {
            Id = _store.Users.DefaultIfEmpty().Max(u => u?.Id ?? 0) + 1,
            Phone = req.Phone.Trim(),
            Email = req.Email.Trim().ToLowerInvariant(),
            FullName = req.FullName.Trim(),
            Role = "Customer", // Assigned on server — never bound from request body
            Verified = false
        };
        user.PasswordHash = _hasher.HashPassword(user, req.Password);
        _store.Users.Add(user);

        var dto = new UserProfileDto(user.Id, user.Email, user.FullName, user.Role, user.Verified);
        return Created(string.Empty, dto);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public ActionResult<AuthResponseDto> Login([FromBody] LoginRequest req)
    {
        var user = _store.Users.FirstOrDefault(u => u.Email.Equals(req.Email, StringComparison.OrdinalIgnoreCase));
        if (user is null)
            return Unauthorized(new { title = "Invalid credentials.", status = 401, traceId = HttpContext.TraceIdentifier });

        var verification = _hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password);
        if (verification == PasswordVerificationResult.Failed)
            return Unauthorized(new { title = "Invalid credentials.", status = 401, traceId = HttpContext.TraceIdentifier });

        return Ok(IssueTokenPair(user));
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public ActionResult<AuthResponseDto> Refresh([FromBody] RefreshRequest req)
    {
        var incomingHash = HashToken(req.RefreshToken);
        var record = _store.RefreshTokens.FirstOrDefault(r => r.TokenHash == incomingHash);

        if (record is null || record.Revoked || record.ExpiresAtUtc <= DateTime.UtcNow)
            return Unauthorized(new { title = "Invalid token.", status = 401, traceId = HttpContext.TraceIdentifier });

        record.Revoked = true; // Rotate: single-use refresh token

        var user = _store.Users.FirstOrDefault(u => u.Id == record.UserId);
        if (user is null)
            return Unauthorized(new { title = "Invalid token.", status = 401, traceId = HttpContext.TraceIdentifier });

        return Ok(IssueTokenPair(user));
    }

    private AuthResponseDto IssueTokenPair(AppUser user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role),
            new("verified", user.Verified ? "true" : "false")
        };

        var signingKey = _config["Jwt:SigningKey"]
            ?? throw new InvalidOperationException("Jwt:SigningKey is not configured.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: creds);

        var rawRefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
        _store.RefreshTokens.Add(new RefreshTokenRecord
        {
            TokenHash = HashToken(rawRefreshToken),
            UserId = user.Id,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
            Revoked = false
        });

        return new AuthResponseDto(new JwtSecurityTokenHandler().WriteToken(jwt), rawRefreshToken, 900);
    }

    private static string HashToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("auth")]
public class AuthController : ControllerBase
{
    private readonly InMemoryStore _store;
    private readonly IPasswordHasher<AppUser> _hasher;
    private readonly IConfiguration _config;

    public AuthController(
        InMemoryStore store,
        IPasswordHasher<AppUser> hasher,
        IConfiguration config)
    {
        _store = store;
        _hasher = hasher;
        _config = config;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public ActionResult<UserProfileDto> Register([FromBody] RegisterRequest req)
    {
        if (_store.Users.Any(u => u.Email.Equals(req.Email, StringComparison.OrdinalIgnoreCase)))
            return Conflict(new { title = "Registration failed.", status = 409, traceId = HttpContext.TraceIdentifier });

        var user = new AppUser
        {
            Id = _store.Users.DefaultIfEmpty().Max(u => u?.Id ?? 0) + 1,
            Phone = req.Phone.Trim(),
            Email = req.Email.Trim().ToLowerInvariant(),
            FullName = req.FullName.Trim(),
            Role = "Customer", // Assigned on server — never bound from request body
            Verified = false
        };
        user.PasswordHash = _hasher.HashPassword(user, req.Password);
        _store.Users.Add(user);

        var dto = new UserProfileDto(user.Id, user.Email, user.FullName, user.Role, user.Verified);
        return Created(string.Empty, dto);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public ActionResult<AuthResponseDto> Login([FromBody] LoginRequest req)
    {
        var user = _store.Users.FirstOrDefault(u => u.Email.Equals(req.Email, StringComparison.OrdinalIgnoreCase));
        if (user is null)
            return Unauthorized(new { title = "Invalid credentials.", status = 401, traceId = HttpContext.TraceIdentifier });

        var verification = _hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password);
        if (verification == PasswordVerificationResult.Failed)
            return Unauthorized(new { title = "Invalid credentials.", status = 401, traceId = HttpContext.TraceIdentifier });

        return Ok(IssueTokenPair(user));
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public ActionResult<AuthResponseDto> Refresh([FromBody] RefreshRequest req)
    {
        var incomingHash = HashToken(req.RefreshToken);
        var record = _store.RefreshTokens.FirstOrDefault(r => r.TokenHash == incomingHash);

        if (record is null || record.Revoked || record.ExpiresAtUtc <= DateTime.UtcNow)
            return Unauthorized(new { title = "Invalid token.", status = 401, traceId = HttpContext.TraceIdentifier });

        record.Revoked = true; // Rotate: single-use refresh token

        var user = _store.Users.FirstOrDefault(u => u.Id == record.UserId);
        if (user is null)
            return Unauthorized(new { title = "Invalid token.", status = 401, traceId = HttpContext.TraceIdentifier });

        return Ok(IssueTokenPair(user));
    }

    private AuthResponseDto IssueTokenPair(AppUser user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role),
            new("verified", user.Verified ? "true" : "false")
        };

        var signingKey = _config["Jwt:SigningKey"]
            ?? throw new InvalidOperationException("Jwt:SigningKey is not configured.");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: creds);

        var rawRefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
        _store.RefreshTokens.Add(new RefreshTokenRecord
        {
            TokenHash = HashToken(rawRefreshToken),
            UserId = user.Id,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
            Revoked = false
        });

        return new AuthResponseDto(new JwtSecurityTokenHandler().WriteToken(jwt), rawRefreshToken, 900);
    }

    private static string HashToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}