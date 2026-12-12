using SelamLibrary.Api.Common;
using SelamLibrary.Api.Domain;

namespace SelamLibrary.Api.Infrastructure;

public sealed class FileLoanNotifier : ILoanNotifier
{
    private readonly string _outboxDir;
    private readonly ILogger<FileLoanNotifier> _log;

    public FileLoanNotifier(IWebHostEnvironment env, ILogger<FileLoanNotifier> log)
    {
        _outboxDir = Path.Combine(env.ContentRootPath, "outbox");
        _log = log;
    }

    public async Task<Result<string>> LoanRequestedAsync(Loan loan, Book book, User member, CancellationToken ct)
    {
        Directory.CreateDirectory(_outboxDir);
        var file = Path.Combine(_outboxDir, $"loan-{loan.Id}-requested.eml");
        var content =
            $"""
             From: noreply@selamlibrary.et
             To: member-{member.Id}@selamlibrary.et
             Subject: Selam Library - Loan Request LN-{loan.CreatedUtc:yyyy}-{loan.Id:D4}
             Date: {DateTime.UtcNow:R}

             Dear {member.FullName},
             Your request for "{book.Title}" by {book.Author} has been recorded.
             Reference: LN-{loan.CreatedUtc:yyyy}-{loan.Id:D4}
             Due Date (UTC): {loan.DueUtc:yyyy-MM-dd}
             """;

        await File.WriteAllTextAsync(file, content, ct);
        _log.LogInformation("Wrote loan requested email artifact for LoanId={LoanId}", loan.Id);
        return Result<string>.Ok(file);
    }

    public async Task<Result<string>> LoanCancelledAsync(Loan loan, Book book, User member, CancellationToken ct)
    {
        Directory.CreateDirectory(_outboxDir);
        var file = Path.Combine(_outboxDir, $"loan-{loan.Id}-cancelled.eml");
        var content =
            $"""
             From: noreply@selamlibrary.et
             To: member-{member.Id}@selamlibrary.et
             Subject: Selam Library - Loan Cancelled LN-{loan.CreatedUtc:yyyy}-{loan.Id:D4}
             Date: {DateTime.UtcNow:R}

             Dear {member.FullName},
             Your loan for "{book.Title}" (Reference LN-{loan.CreatedUtc:yyyy}-{loan.Id:D4}) has been cancelled.
             """;

        await File.WriteAllTextAsync(file, content, ct);
        _log.LogInformation("Wrote loan cancelled email artifact for LoanId={LoanId}", loan.Id);
        return Result<string>.Ok(file);
    }
}