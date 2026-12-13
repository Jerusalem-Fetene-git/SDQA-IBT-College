// Notifications/EmailChannel.cs
namespace AddisEats.Api.Notifications;

public class EmailChannel : INotificationChannel
{
    private readonly IEmailSender _sender;
    private readonly TemplateRenderer _templates;

    public EmailChannel(IEmailSender sender, TemplateRenderer templates)
    {
        _sender = sender;
        _templates = templates;
    }

    public string Name => "email";

    public bool CanHandle(Recipient recipient) =>
        !string.IsNullOrWhiteSpace(recipient.Email);

    public Task<Result<string>> SendAsync(Notification notification, CancellationToken ct)
    {
        var (html, text) = _templates.RenderEmail(
            notification.TemplateName,
            notification.Culture,
            notification.TemplateValues);

        var message = new EmailMessage(
            To: notification.Recipient.Email!,
            Subject: TemplateRenderer.SanitizeHeaderValue(notification.Subject),
            HtmlBody: html,
            TextBody: text,
            ReplyTo: "support@addiseats.example.com",
            IdempotencyKey: notification.IdempotencyKey);

        return _sender.SendAsync(message, ct);
    }
}