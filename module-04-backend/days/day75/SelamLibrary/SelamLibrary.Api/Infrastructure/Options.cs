using System.ComponentModel.DataAnnotations;

namespace SelamLibrary.Api.Infrastructure;

public sealed class JwtOptions
{
    [Required, MinLength(32)]
    public string SigningKey { get; set; } = "";

    [Required]
    public string Issuer { get; set; } = "";

    [Required]
    public string Audience { get; set; } = "";

    [Range(1, 1440)]
    public int AccessTokenMinutes { get; set; } = 15;

    [Range(1, 90)]
    public int RefreshTokenDays { get; set; } = 7;
}

public sealed class FeatureOptions
{
    public bool Notifications { get; set; }
}

public sealed class SmtpOptions
{
    [Required]
    public string Host { get; set; } = "";

    [Range(1, 65535)]
    public int Port { get; set; } = 2525;

    [Required, EmailAddress]
    public string FromAddress { get; set; } = "";
}

public sealed class RateLimitOptions
{
    [Range(1, 1000)]
    public int LoginPermitLimit { get; set; } = 5;

    [Range(1, 3600)]
    public int LoginWindowSeconds { get; set; } = 5;

    [Range(1, 1000)]
    public int WritePermitLimit { get; set; } = 20;

    [Range(1, 3600)]
    public int WriteWindowSeconds { get; set; } = 60;
}