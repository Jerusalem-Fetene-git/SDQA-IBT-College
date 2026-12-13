using AddisEats.Api.Services;

namespace AddisEats.Api.Notifications;

public class NotificationDispatcher
{
    private const int MaxAttempts = 5;

    // Transactional notifications are exempt from opt-out preferences
    private static readonly HashSet<string> AlwaysSend = new(StringComparer.OrdinalIgnoreCase)
    {
        "OrderPlaced",
        "OrderCancelled",
        "PaymentFailed"
    };

    private readonly IEnumerable<INotificationChannel> _channels;
    private readonly InMemoryStore _store;
    private readonly ILogger<NotificationDispatcher> _logger;

    public NotificationDispatcher(
        IEnumerable<INotificationChannel> channels,
        InMemoryStore store,
        ILogger<NotificationDispatcher> logger)
    {
        _channels = channels;
        _store = store;
        _logger = logger;
    }

    public async Task DispatchAsync(
        Notification notification,
        IReadOnlyCollection<string> targetChannelNames,
        CancellationToken ct)
    {
        foreach (var channelName in targetChannelNames)
        {
            var channel = _channels.FirstOrDefault(c =>
                c.Name.Equals(channelName, StringComparison.OrdinalIgnoreCase));

            if (channel is null || !channel.CanHandle(notification.Recipient))
                continue;

            if (!IsAllowedByPreferences(notification, channel.Name))
            {
                _logger.LogInformation(
                    "Skipped non-transactional notification due to user preference. Kind={Kind}, Channel={Channel}, CorrelationId={CorrelationId}",
                    notification.Kind, channel.Name, notification.CorrelationId);
                continue;
            }

            var channelKey = $"{notification.IdempotencyKey}:{channel.Name}";

            // Idempotency check: never send twice for the same key
            var existing = _store.SentNotifications.FirstOrDefault(s => s.IdempotencyKey == channelKey);
            if (existing is not null)
            {
                _logger.LogInformation(
                    "Idempotent hit; skipping duplicate send. Key={Key}, CorrelationId={CorrelationId}",
                    channelKey, notification.CorrelationId);
                continue;
            }

            var channelNotification = notification with { IdempotencyKey = channelKey };
            await SendWithRetryAsync(channel, channelNotification, ct);
        }
    }

    private bool IsAllowedByPreferences(Notification notification, string channelName)
    {
        if (AlwaysSend.Contains(notification.Kind))
            return true;

        var pref = _store.NotificationPreferences.FirstOrDefault(p =>
            p.UserId == notification.Recipient.UserId &&
            p.Kind.Equals(notification.Kind, StringComparison.OrdinalIgnoreCase));

        if (pref is null) return true; // Default opt-in for order status unless user disabled it

        return channelName switch
        {
            "email" => pref.Email,
            "sms" => pref.Sms,
            _ => true
        };
    }

    private async Task SendWithRetryAsync(
        INotificationChannel channel,
        Notification notification,
        CancellationToken ct)
    {
        Result<string>? lastResult = null;

        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            lastResult = await channel.SendAsync(notification, ct);
            if (lastResult.IsSuccess)
            {
                _store.SentNotifications.Add(new SentNotificationRecord(
                    notification.IdempotencyKey,
                    notification.EventType,
                    channel.Name,
                    notification.Recipient.UserId,
                    lastResult.Value!,
                    notification.CorrelationId,
                    DateTime.UtcNow));

                _logger.LogInformation(
                    "Notification delivered. Event={Event}, Channel={Channel}, Attempt={Attempt}, ProviderId={ProviderId}, CorrelationId={CorrelationId}",
                    notification.EventType, channel.Name, attempt, lastResult.Value, notification.CorrelationId);
                return;
            }

            _logger.LogWarning(
                "Notification attempt failed. Event={Event}, Channel={Channel}, Attempt={Attempt}/{MaxAttempts}, ErrorCode={ErrorCode}, Transient={Transient}, CorrelationId={CorrelationId}",
                notification.EventType, channel.Name, attempt, MaxAttempts, lastResult.ErrorCode, lastResult.IsTransient, notification.CorrelationId);

            if (!lastResult.IsTransient || attempt == MaxAttempts)
                break;

            // Exponential backoff: 1s, 2s, 4s, 8s
            var delaySeconds = (int)Math.Pow(2, attempt - 1);
            await Task.Delay(TimeSpan.FromSeconds(delaySeconds), ct);
        }

        // Move to dead-letter table after max attempts or non-transient failure
        _store.DeadLetters.Add(new DeadLetterNotification(
            notification.IdempotencyKey,
            notification.EventType,
            channel.Name,
            notification.Recipient.UserId,
            lastResult is { IsTransient: false } ? 1 : MaxAttempts,
            lastResult?.ErrorCode ?? "UNKNOWN",
            lastResult?.ErrorMessage ?? "Notification delivery failed.",
            notification.CorrelationId,
            DateTime.UtcNow));
    }
}