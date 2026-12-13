// Notifications/ISmsSender.cs
namespace AddisEats.Api.Notifications;

public record SmsMessage(string ToPhone, string Body, string? IdempotencyKey = null);

public interface ISmsSender
{
    Task<Result<string>> SendAsync(SmsMessage message, CancellationToken ct);
}