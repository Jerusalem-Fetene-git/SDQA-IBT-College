// Notifications/INotificationChannel.cs
namespace AddisEats.Api.Notifications;

public record Recipient(
    int UserId,
    string FullName,
    string? Email,
    string? Phone);

public record Notification(
    string EventType,
    string Kind,                 // e.g. "OrderPlaced", "OrderCancelled", "OrderStatus"
    string CorrelationId,
    Recipient Recipient,
    string Subject,
    string TemplateName,
    string Culture,
    IReadOnlyDictionary<string, string> TemplateValues,
    string SmsBody,
    string IdempotencyKey);

public interface INotificationChannel
{
    string Name { get; } // "email", "sms"
    bool CanHandle(Recipient recipient);
    Task<Result<string>> SendAsync(Notification notification, CancellationToken ct);
}