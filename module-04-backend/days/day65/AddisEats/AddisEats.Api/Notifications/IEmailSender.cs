namespace AddisEats.Api.Notifications;

public record EmailMessage(
    string To,
    string Subject,
    string HtmlBody,
    string TextBody,
    string? ReplyTo = null,
    string? IdempotencyKey = null);

public interface IEmailSender
{
    Task<Result<string>> SendAsync(EmailMessage message, CancellationToken ct);
}