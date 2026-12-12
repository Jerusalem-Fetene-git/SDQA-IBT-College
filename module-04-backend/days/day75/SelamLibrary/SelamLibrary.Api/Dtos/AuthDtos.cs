using System.ComponentModel.DataAnnotations;
using SelamLibrary.Api.Common;

namespace SelamLibrary.Api.Dtos;

public record RegisterRequest
{
    /// <example>0911998877</example>
    [Required, EthiopianMobile]
    public string Phone { get; init; } = "";

    /// <example>Selamawit Girma</example>
    [Required, MinLength(2), MaxLength(100)]
    public string FullName { get; init; } = "";

    /// <example>Library@2026!</example>
    [Required, MinLength(8), MaxLength(100)]
    public string Password { get; init; } = "";
}

public record LoginRequest
{
    /// <example>0911223344</example>
    [Required, EthiopianMobile]
    public string Phone { get; init; } = "";

    /// <example>Library@2026!</example>
    [Required]
    public string Password { get; init; } = "";
}

public record RefreshRequest
{
    /// <example>base64-refresh-token</example>
    [Required, MaxLength(512)]
    public string RefreshToken { get; init; } = "";
}

public record LogoutRequest
{
    /// <example>base64-refresh-token</example>
    [Required, MaxLength(512)]
    public string RefreshToken { get; init; } = "";
}

public record AuthDto(
    int UserId,
    string FullName,
    string Role,
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresUtc);