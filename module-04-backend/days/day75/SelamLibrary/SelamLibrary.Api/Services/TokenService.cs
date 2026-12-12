using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SelamLibrary.Api.Domain;
using SelamLibrary.Api.Infrastructure;

namespace SelamLibrary.Api.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresUtc) CreateAccessToken(User user);
    RefreshToken CreateRefreshToken(int userId);
}

public sealed class TokenService : ITokenService
{
    private readonly JwtOptions _options;

    public TokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public (string Token, DateTime ExpiresUtc) CreateAccessToken(User user)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
        var expires = DateTime.UtcNow.AddMinutes(_options.AccessTokenMinutes);

        var jwt = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return (new JwtSecurityTokenHandler().WriteToken(jwt), expires);
    }

    public RefreshToken CreateRefreshToken(int userId)
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return new RefreshToken
        {
            Token = Convert.ToBase64String(bytes),
            UserId = userId,
            ExpiresUtc = DateTime.UtcNow.AddDays(_options.RefreshTokenDays)
        };
    }
}