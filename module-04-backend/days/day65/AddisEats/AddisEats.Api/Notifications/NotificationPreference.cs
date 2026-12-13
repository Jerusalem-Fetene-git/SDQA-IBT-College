namespace AddisEats.Api.Notifications;

public class NotificationPreference
{
    public int UserId { get; init; }
    public string Kind { get; init; } = "OrderStatus";
    public bool Email { get; set; } = true;
    public bool Sms { get; set; } = true;
}

public record SentNotificationRecord(
    string IdempotencyKey,
    string EventType,
    string Channel,
    int RecipientUserId,
    string ProviderMessageId,
    string CorrelationId,
    DateTime SentAtUtc);

public record DeadLetterNotification(
    string IdempotencyKey,
    string EventType,
    string Channel,
    int RecipientUserId,
    int Attempts,
    string LastErrorCode,
    string LastErrorMessage,
    string CorrelationId,
    DateTime FailedAtUtc);

public record DigestEntry(
    int RestaurantId,
    string OrderRef,
    decimal TotalEtb,
    DateTime DeliveredAtUtc);