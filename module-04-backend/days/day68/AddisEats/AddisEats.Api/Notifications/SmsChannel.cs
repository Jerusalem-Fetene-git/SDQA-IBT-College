// Notifications/SmsChannel.cs
namespace AddisEats.Api.Notifications;

public class SmsChannel : INotificationChannel
{
    private readonly ISmsSender _sender;

    public SmsChannel(ISmsSender sender)
    {
        _sender = sender;
    }

    public string Name => "sms";

    public bool CanHandle(Recipient recipient) =>
        Formatting.NormalizeEthiopianPhone(recipient.Phone) is not null;

    public Task<Result<string>> SendAsync(Notification notification, CancellationToken ct)
    {
        var msg = new SmsMessage(
            ToPhone: notification.Recipient.Phone!,
            Body: notification.SmsBody,
            IdempotencyKey: notification.IdempotencyKey);

        return _sender.SendAsync(msg, ct);
    }
}