using System.Net.Mail;
using Microsoft.Extensions.Options;
using SelamLibrary.Api.Common;
using SelamLibrary.Api.Domain;

namespace SelamLibrary.Api.Infrastructure;

public sealed class SmtpLoanNotifier : ILoanNotifier
{
    private readonly SmtpOptions _smtp;
    private readonly ILogger<SmtpLoanNotifier> _log;

    public SmtpLoanNotifier(IOptions<SmtpOptions> smtp, ILogger<SmtpLoanNotifier> log)
    {
        _smtp = smtp.Value;
        _log = log;
    }

    public Task<Result<string>> LoanRequestedAsync(Loan loan, Book book, User member, CancellationToken ct)
        => SendAsync(
            $"member-{member.Id}@selamlibrary.et",
            $"Selam Library - Loan Request LN-{loan.CreatedUtc:yyyy}-{loan.Id:D4}",
            $"Your loan for \"{book.Title}\" is recorded. Due UTC: {loan.DueUtc:yyyy-MM-dd}.",
            loan.Id,
            ct);

    public Task<Result<string>> LoanCancelledAsync(Loan loan, Book book, User member, CancellationToken ct)
        => SendAsync(
            $"member-{member.Id}@selamlibrary.et",
            $"Selam Library - Loan Cancelled LN-{loan.CreatedUtc:yyyy}-{loan.Id:D4}",
            $"Your loan for \"{book.Title}\" has been cancelled.",
            loan.Id,
            ct);

    private async Task<Result<string>> SendAsync(
        string to,
        string subject,
        string body,
        int loanId,
        CancellationToken ct)
    {
        try
        {
            using var client = new SmtpClient(_smtp.Host, _smtp.Port);
            using var msg = new MailMessage(_smtp.FromAddress, to, subject, body);
            await client.SendMailAsync(msg, ct);
            _log.LogInformation("Sent SMTP notification for LoanId={LoanId}", loanId);
            return Result<string>.Ok("smtp-sent");
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "SMTP delivery failed for LoanId={LoanId}; degrading without affecting core loan", loanId);
            return Result<string>.Fail(Errors.NotificationFailed);
        }
    }
}