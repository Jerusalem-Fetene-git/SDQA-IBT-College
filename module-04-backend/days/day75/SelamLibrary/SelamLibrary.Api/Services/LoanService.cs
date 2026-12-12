using SelamLibrary.Api.Common;
using SelamLibrary.Api.Domain;
using SelamLibrary.Api.Dtos;
using SelamLibrary.Api.Infrastructure;
using SelamLibrary.Api.Repositories;

namespace SelamLibrary.Api.Services;

public interface ILoanService
{
    Task<Result<LoanDto>> BorrowAsync(CreateLoanRequest req, int memberId, CancellationToken ct);
    Task<Loan?> GetEntityAsync(int id, CancellationToken ct);
    Task<Result<LoanDto>> ToDtoAsync(Loan loan, CancellationToken ct);
    Task<Result<PagedResult<LoanDto>>> ForMemberAsync(int memberId, LoanQuery query, CancellationToken ct);
    Task<Result<LoanDto>> ApproveAsync(Loan loan, CancellationToken ct);
    Task<Result<LoanDto>> CheckoutAsync(Loan loan, CancellationToken ct);
    Task<Result<LoanDto>> ReturnAsync(Loan loan, CancellationToken ct);
    Task<Result<LoanDto>> CancelAsync(Loan loan, CancellationToken ct);
}

public sealed class LoanService : ILoanService
{
    private const int MaxActiveLoansPerMember = 3;

    private readonly ILoanRepository _loans;
    private readonly IBookRepository _books;
    private readonly IBranchRepository _branches;
    private readonly IUserRepository _users;
    private readonly JobQueue _queue;
    private readonly ILogger<LoanService> _log;

    public LoanService(
        ILoanRepository loans,
        IBookRepository books,
        IBranchRepository branches,
        IUserRepository users,
        JobQueue queue,
        ILogger<LoanService> log)
    {
        _loans = loans;
        _books = books;
        _branches = branches;
        _users = users;
        _queue = queue;
        _log = log;
    }

    public async Task<Result<LoanDto>> BorrowAsync(CreateLoanRequest req, int memberId, CancellationToken ct)
    {
        var book = await _books.GetByIdAsync(req.BookId, ct);
        if (book is null)
            return Result<LoanDto>.Fail(Errors.BookNotFound);

        // Invariant 1: A member may hold at most 3 active loans
        var activeForMember = await _loans.CountActiveForMemberAsync(memberId, ct);
        if (activeForMember >= MaxActiveLoansPerMember)
            return Result<LoanDto>.Fail(Errors.ActiveLoanLimitReached);

        var now = DateTime.UtcNow;
        var candidate = new Loan
        {
            BookId = book.Id,
            MemberId = memberId,
            Status = LoanStatus.Requested,
            CreatedUtc = now,
            DueUtc = now.AddDays(14)
        };

        // Invariant 2 (The Hard Thing): Active loans for a book never exceed TotalCopies
        var created = await _loans.TryBorrowAsync(candidate, book.TotalCopies, ct);
        if (created is null)
            return Result<LoanDto>.Fail(Errors.NoCopiesAvailable);

        _log.LogInformation("LoanId={LoanId} created for BookId={BookId} by MemberId={MemberId}",
            created.Id, book.Id, memberId);

        // Never block the request thread on external notification delivery
        await _queue.EnqueueAsync(new NotifyJob(created.Id, NotifyKind.LoanRequested), ct);

        return await ToDtoAsync(created, ct);
    }

    public Task<Loan?> GetEntityAsync(int id, CancellationToken ct)
        => _loans.GetByIdAsync(id, ct);

    public async Task<Result<LoanDto>> ToDtoAsync(Loan loan, CancellationToken ct)
    {
        var book = await _books.GetByIdAsync(loan.BookId, ct);
        var branch = await _branches.GetByIdAsync(book!.BranchId, ct);
        var member = await _users.GetByIdAsync(loan.MemberId, ct);
        return Result<LoanDto>.Ok(loan.ToDto(book, branch!, member!));
    }

    public async Task<Result<PagedResult<LoanDto>>> ForMemberAsync(int memberId, LoanQuery query, CancellationToken ct)
    {
        var page = Math.Max(query.Page, 1);
        var limit = Math.Clamp(query.Limit, 1, 100);

        var (loans, total) = await _loans.ForMemberAsync(memberId, page, limit, ct);
        var branchMap = (await _branches.ListAsync(ct)).ToDictionary(b => b.Id);
        var member = await _users.GetByIdAsync(memberId, ct);

        var dtos = new List<LoanDto>(loans.Count);
        foreach (var l in loans)
        {
            var book = await _books.GetByIdAsync(l.BookId, ct);
            dtos.Add(l.ToDto(book!, branchMap[book!.BranchId], member!));
        }

        return Result<PagedResult<LoanDto>>.Ok(new PagedResult<LoanDto>(dtos, page, limit, total));
    }

    public async Task<Result<LoanDto>> ApproveAsync(Loan loan, CancellationToken ct)
    {
        var err = CanApprove(loan);
        if (err is not null) return Result<LoanDto>.Fail(err);

        loan.Status = LoanStatus.Approved;
        await _loans.UpdateAsync(loan, ct);
        _log.LogInformation("LoanId={LoanId} approved", loan.Id);
        return await ToDtoAsync(loan, ct);
    }

    public async Task<Result<LoanDto>> CheckoutAsync(Loan loan, CancellationToken ct)
    {
        var err = CanCheckout(loan);
        if (err is not null) return Result<LoanDto>.Fail(err);

        loan.Status = LoanStatus.CheckedOut;
        await _loans.UpdateAsync(loan, ct);
        _log.LogInformation("LoanId={LoanId} checked out", loan.Id);
        return await ToDtoAsync(loan, ct);
    }

    public async Task<Result<LoanDto>> ReturnAsync(Loan loan, CancellationToken ct)
    {
        var err = CanReturn(loan);
        if (err is not null) return Result<LoanDto>.Fail(err);

        loan.Status = LoanStatus.Returned;
        loan.ReturnedUtc = DateTime.UtcNow;
        await _loans.UpdateAsync(loan, ct);
        _log.LogInformation("LoanId={LoanId} returned", loan.Id);
        return await ToDtoAsync(loan, ct);
    }

    public async Task<Result<LoanDto>> CancelAsync(Loan loan, CancellationToken ct)
    {
        var err = CanCancel(loan);
        if (err is not null) return Result<LoanDto>.Fail(err);

        loan.Status = LoanStatus.Cancelled;
        loan.CancelledUtc = DateTime.UtcNow;
        await _loans.UpdateAsync(loan, ct);
        _log.LogInformation("LoanId={LoanId} cancelled", loan.Id);

        await _queue.EnqueueAsync(new NotifyJob(loan.Id, NotifyKind.LoanCancelled), ct);
        return await ToDtoAsync(loan, ct);
    }

    private static Error? CanApprove(Loan l) => l.Status switch
    {
        LoanStatus.Requested => null,
        LoanStatus.Approved => Errors.AlreadyApproved,
        LoanStatus.CheckedOut => Errors.AlreadyCheckedOut,
        LoanStatus.Returned => Errors.AlreadyReturned,
        LoanStatus.Cancelled => Errors.AlreadyCancelled,
        LoanStatus.Overdue => Errors.IllegalTransition,
        _ => Errors.IllegalTransition
    };

    private static Error? CanCheckout(Loan l) => l.Status switch
    {
        LoanStatus.Requested or LoanStatus.Approved => null,
        LoanStatus.CheckedOut => Errors.AlreadyCheckedOut,
        LoanStatus.Returned => Errors.AlreadyReturned,
        LoanStatus.Cancelled => Errors.AlreadyCancelled,
        LoanStatus.Overdue => Errors.IllegalTransition,
        _ => Errors.IllegalTransition
    };

    private static Error? CanReturn(Loan l) => l.Status switch
    {
        LoanStatus.CheckedOut or LoanStatus.Overdue => null,
        LoanStatus.Returned => Errors.AlreadyReturned,
        LoanStatus.Cancelled => Errors.AlreadyCancelled,
        LoanStatus.Requested or LoanStatus.Approved => Errors.IllegalTransition,
        _ => Errors.IllegalTransition
    };

    private static Error? CanCancel(Loan l) => l.Status switch
    {
        LoanStatus.Requested or LoanStatus.Approved => null,
        LoanStatus.CheckedOut => Errors.AlreadyCheckedOut,
        LoanStatus.Returned => Errors.AlreadyReturned,
        LoanStatus.Cancelled => Errors.AlreadyCancelled,
        LoanStatus.Overdue => Errors.IllegalTransition,
        _ => Errors.IllegalTransition
    };
}