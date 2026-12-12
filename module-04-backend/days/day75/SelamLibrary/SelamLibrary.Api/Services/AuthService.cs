using Microsoft.AspNetCore.Identity;
using SelamLibrary.Api.Common;
using SelamLibrary.Api.Domain;
using SelamLibrary.Api.Dtos;
using SelamLibrary.Api.Repositories;

namespace SelamLibrary.Api.Services;

public interface IAuthService
{
    Task<Result<AuthDto>> RegisterAsync(RegisterRequest req, CancellationToken ct);
    Task<Result<AuthDto>> LoginAsync(LoginRequest req, CancellationToken ct);
    Task<Result<AuthDto>> RefreshAsync(string refreshToken, CancellationToken ct);
    Task<Result<bool>> LogoutAsync(string refreshToken, int userId, CancellationToken ct);
}

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IPasswordHasher<User> _hasher;
    private readonly ITokenService _tokens;
    private readonly ILogger<AuthService> _log;

    public AuthService(
        IUserRepository users,
        IRefreshTokenRepository refreshTokens,
        IPasswordHasher<User> hasher,
        ITokenService tokens,
        ILogger<AuthService> log)
    {
        _users = users;
        _refreshTokens = refreshTokens;
        _hasher = hasher;
        _tokens = tokens;
        _log = log;
    }

    public async Task<Result<AuthDto>> RegisterAsync(RegisterRequest req, CancellationToken ct)
    {
        if (await _users.ExistsByPhoneAsync(req.Phone, ct))
            return Result<AuthDto>.Fail(Errors.PhoneAlreadyRegistered);

        var user = new User
        {
            Phone = req.Phone,
            FullName = req.FullName.Trim(),
            Role = "Member", // server-assigned, never from request DTO
            CreatedUtc = DateTime.UtcNow
        };
        user.PasswordHash = _hasher.HashPassword(user, req.Password);

        var created = await _users.AddAsync(user, ct);
        _log.LogInformation("Registered new member UserId={UserId}", created.Id);
        return await IssuePairAsync(created, ct);
    }

    public async Task<Result<AuthDto>> LoginAsync(LoginRequest req, CancellationToken ct)
    {
        var user = await _users.GetByPhoneAsync(req.Phone, ct);
        if (user is null)
            return Result<AuthDto>.Fail(Errors.InvalidCredentials);

        var verify = _hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password);
        if (verify == PasswordVerificationResult.Failed)
            return Result<AuthDto>.Fail(Errors.InvalidCredentials);

        _log.LogInformation("Login succeeded for UserId={UserId}", user.Id);
        return await IssuePairAsync(user, ct);
    }

    public async Task<Result<AuthDto>> RefreshAsync(string refreshToken, CancellationToken ct)
    {
        var existing = await _refreshTokens.GetAsync(refreshToken, ct);
        if (existing is null || !existing.IsActive)
            return Result<AuthDto>.Fail(Errors.InvalidRefreshToken);

        var user = await _users.GetByIdAsync(existing.UserId, ct);
        if (user is null)
            return Result<AuthDto>.Fail(Errors.InvalidRefreshToken);

        var nextRefresh = _tokens.CreateRefreshToken(user.Id);
        existing.RevokedUtc = DateTime.UtcNow;
        existing.ReplacedBy = nextRefresh.Token;

        await _refreshTokens.UpdateAsync(existing, ct);
        await _refreshTokens.AddAsync(nextRefresh, ct);

        var (access, exp) = _tokens.CreateAccessToken(user);
        _log.LogInformation("Rotated refresh token for UserId={UserId}", user.Id);

        return Result<AuthDto>.Ok(new AuthDto(
            user.Id,
            user.FullName,
            user.Role,
            access,
            nextRefresh.Token,
            exp));
    }

    public async Task<Result<bool>> LogoutAsync(string refreshToken, int userId, CancellationToken ct)
    {
        var existing = await _refreshTokens.GetAsync(refreshToken, ct);
        if (existing is not null && existing.UserId == userId && existing.RevokedUtc is null)
        {
            existing.RevokedUtc = DateTime.UtcNow;
            await _refreshTokens.UpdateAsync(existing, ct);
            _log.LogInformation("Revoked refresh token for UserId={UserId}", userId);
        }

        return Result<bool>.Ok(true);
    }

    private async Task<Result<AuthDto>> IssuePairAsync(User user, CancellationToken ct)
    {
        var (access, exp) = _tokens.CreateAccessToken(user);
        var refresh = _tokens.CreateRefreshToken(user.Id);
        await _refreshTokens.AddAsync(refresh, ct);

        return Result<AuthDto>.Ok(new AuthDto(
            user.Id,
            user.FullName,
            user.Role,
            access,
            refresh.Token,
            exp));
    }
}