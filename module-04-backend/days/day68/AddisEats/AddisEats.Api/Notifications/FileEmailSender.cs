using System.Collections.Concurrent;
using System.Text;

namespace AddisEats.Api.Notifications;

public class FileEmailSender : IEmailSender
{
    private static readonly ConcurrentDictionary<string, int> SimulatedFailures = new();
    private readonly string _outboxPath;
    private readonly ILogger<FileEmailSender> _logger;

    public FileEmailSender(IWebHostEnvironment env, IConfiguration config, ILogger<FileEmailSender> logger)
    {
        _logger = logger;
        var configured = config["Notifications:OutboxPath"];
        _outboxPath = string.IsNullOrWhiteSpace(configured)
            ? Path.GetFullPath(Path.Combine(env.ContentRootPath, "..", "addiseats-outbox"))
            : Path.GetFullPath(configured);

        Directory.CreateDirectory(_outboxPath);
    }

    public async Task<Result<string>> SendAsync(EmailMessage message, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(message.To) || !message.To.Contains('@'))
            return Result<string>.Fail("INVALID_EMAIL", "Recipient email address is invalid.", isTransient: false);

        if (message.To.EndsWith("@bounced.example.com", StringComparison.OrdinalIgnoreCase))
            return Result<string>.Fail("HARD_BOUNCE", "Mailbox does not exist.", isTransient: false);

        // Exercise 6 deterministic simulation: fail first 2 attempts for retry.test@example.com
        if (message.To.Equals("retry.test@example.com", StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrEmpty(message.IdempotencyKey))
        {
            var count = SimulatedFailures.AddOrUpdate(message.IdempotencyKey, 1, (_, prev) => prev + 1);
            if (count <= 2)
            {
                return Result<string>.Fail("PROVIDER_TIMEOUT", "Simulated provider timeout.", isTransient: true);
            }
        }

        var providerId = $"eml-{Guid.NewGuid():N}";
        var safeSubject = TemplateRenderer.SanitizeHeaderValue(message.Subject);
        var replyTo = TemplateRenderer.SanitizeHeaderValue(message.ReplyTo ?? "support@addiseats.example.com");
        var boundary = $"----AddisEatsAlt_{Guid.NewGuid():N}";

        var eml = new StringBuilder()
            .AppendLine($"From: Addis Eats <orders@addiseats.example.com>")
            .AppendLine($"Reply-To: {replyTo}")
            .AppendLine($"To: {TemplateRenderer.SanitizeHeaderValue(message.To)}")
            .AppendLine($"Subject: {safeSubject}")
            .AppendLine($"Date: {DateTimeOffset.UtcNow:R}")
            .AppendLine($"Message-ID: <{providerId}@addiseats.example.com>")
            .AppendLine($"X-Idempotency-Key: {TemplateRenderer.SanitizeHeaderValue(message.IdempotencyKey)}")
            .AppendLine("MIME-Version: 1.0")
            .AppendLine($"Content-Type: multipart/alternative; boundary=\"{boundary}\"")
            .AppendLine()
            .AppendLine($"--{boundary}")
            .AppendLine("Content-Type: text/plain; charset=utf-8")
            .AppendLine("Content-Transfer-Encoding: 8bit")
            .AppendLine()
            .AppendLine(message.TextBody)
            .AppendLine()
            .AppendLine($"--{boundary}")
            .AppendLine("Content-Type: text/html; charset=utf-8")
            .AppendLine("Content-Transfer-Encoding: 8bit")
            .AppendLine()
            .AppendLine(message.HtmlBody)
            .AppendLine()
            .AppendLine($"--{boundary}--")
            .ToString();

        var fileName = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}-{providerId}.eml";
        var fullPath = Path.Combine(_outboxPath, fileName);
        await File.WriteAllTextAsync(fullPath, eml, Encoding.UTF8, ct);

        _logger.LogInformation("Email written to outbox. ProviderMessageId={ProviderId}, Key={Key}",
            providerId, message.IdempotencyKey);

        return Result<string>.Ok(providerId);
    }
}