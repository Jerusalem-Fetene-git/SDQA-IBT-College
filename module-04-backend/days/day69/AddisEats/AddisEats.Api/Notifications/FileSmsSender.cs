// Notifications/FileSmsSender.cs
using System.Text;

namespace AddisEats.Api.Notifications;

public class FileSmsSender : ISmsSender
{
    private readonly string _outboxPath;
    private readonly ILogger<FileSmsSender> _logger;

    public FileSmsSender(IWebHostEnvironment env, IConfiguration config, ILogger<FileSmsSender> logger)
    {
        _logger = logger;
        var configured = config["Notifications:OutboxPath"];
        _outboxPath = string.IsNullOrWhiteSpace(configured)
            ? Path.GetFullPath(Path.Combine(env.ContentRootPath, "..", "addiseats-outbox"))
            : Path.GetFullPath(configured);

        Directory.CreateDirectory(_outboxPath);
    }

    public async Task<Result<string>> SendAsync(SmsMessage message, CancellationToken ct)
    {
        var normalizedPhone = Formatting.NormalizeEthiopianPhone(message.ToPhone);
        if (normalizedPhone is null)
            return Result<string>.Fail("INVALID_PHONE", "Invalid Ethiopian phone number.", isTransient: false);

        var body = TemplateRenderer.SanitizeHeaderValue(message.Body);
        var isUnicode = Formatting.ContainsNonGsmCharacters(body);
        var limit = isUnicode ? 70 : 160;
        var segments = (int)Math.Ceiling(body.Length / (double)limit);

        var providerId = $"sms-{Guid.NewGuid():N}";
        var content = new StringBuilder()
            .AppendLine($"To: {normalizedPhone}")
            .AppendLine($"Provider-ID: {providerId}")
            .AppendLine($"Idempotency-Key: {message.IdempotencyKey}")
            .AppendLine($"Encoding: {(isUnicode ? "UCS-2 (70-char limit)" : "GSM-7 (160-char limit)")}")
            .AppendLine($"Characters: {body.Length} | Segments: {segments}")
            .AppendLine("---")
            .AppendLine(body)
            .ToString();

        var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}-{providerId}.sms.txt";
        await File.WriteAllTextAsync(Path.Combine(_outboxPath, fileName), content, Encoding.UTF8, ct);

        _logger.LogInformation("SMS written to outbox. ProviderMessageId={ProviderId}, Segments={Segments}, Key={Key}",
            providerId, segments, message.IdempotencyKey);

        return Result<string>.Ok(providerId);
    }
}