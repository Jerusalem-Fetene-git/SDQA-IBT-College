using SelamLibrary.Api.Common;
using SelamLibrary.Api.Domain;

namespace SelamLibrary.Api.Infrastructure;

public interface ILoanNotifier
{
    Task<Result<string>> LoanRequestedAsync(Loan loan, Book book, User member, CancellationToken ct);
    Task<Result<string>> LoanCancelledAsync(Loan loan, Book book, User member, CancellationToken ct);
}