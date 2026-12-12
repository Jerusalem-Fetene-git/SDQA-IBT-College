using SelamLibrary.Api.Repositories;

namespace SelamLibrary.Api.Infrastructure;

public sealed class NotificationWorker : BackgroundService
{
    private readonly JobQueue _queue;
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<NotificationWorker> _log;

    public NotificationWorker(
        JobQueue queue,
        IServiceScopeFactory scopes,
        ILogger<NotificationWorker> log)
    {
        _queue = queue;
        _scopes = scopes;
        _log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var job in _queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopes.CreateScope();
                var loans = scope.ServiceProvider.GetRequiredService<ILoanRepository>();
                var books = scope.ServiceProvider.GetRequiredService<IBookRepository>();
                var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
                var notifier = scope.ServiceProvider.GetRequiredService<ILoanNotifier>();

                var loan = await loans.GetByIdAsync(job.LoanId, stoppingToken);
                if (loan is null) continue;

                var book = await books.GetByIdAsync(loan.BookId, stoppingToken);
                var member = await users.GetByIdAsync(loan.MemberId, stoppingToken);
                if (book is null || member is null) continue;

                var result = job.Kind switch
                {
                    NotifyKind.LoanRequested => await notifier.LoanRequestedAsync(loan, book, member, stoppingToken),
                    NotifyKind.LoanCancelled => await notifier.LoanCancelledAsync(loan, book, member, stoppingToken),
                    _ => throw new ArgumentOutOfRangeException()
                };

                if (!result.IsSuccess)
                {
                    _log.LogWarning("Notification job degraded for LoanId={LoanId}: {Code}",
                        job.LoanId, result.Error!.Code);
                }
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _log.LogWarning(ex, "NotificationWorker failed processing LoanId={LoanId}", job.LoanId);
            }
        }
    }
}