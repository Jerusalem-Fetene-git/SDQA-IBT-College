using System.Collections.Concurrent;
using SelamLibrary.Api.Domain;

namespace SelamLibrary.Api.Repositories.InMemory;

public sealed class InMemoryLoanRepository : ILoanRepository
{
    private readonly ConcurrentDictionary<int, Loan> _items = new();
    private readonly object _borrowGate = new();
    private int _nextId;

    public InMemoryLoanRepository()
    {
        foreach (var loan in Seed.Loans())
        {
            _items[loan.Id] = loan;
            if (loan.Id > _nextId) _nextId = loan.Id;
        }
    }

    private static bool IsActive(Loan l)
        => l.Status != LoanStatus.Returned && l.Status != LoanStatus.Cancelled;

    public Task<Loan?> GetByIdAsync(int id, CancellationToken ct)
        => Task.FromResult(_items.GetValueOrDefault(id));

    public Task<int> CountActiveForBookAsync(int bookId, CancellationToken ct)
        => Task.FromResult(_items.Values.Count(l => l.BookId == bookId && IsActive(l)));

    public Task<IReadOnlyDictionary<int, int>> GetActiveCountsByBookAsync(CancellationToken ct)
    {
        IReadOnlyDictionary<int, int> counts = _items.Values
            .Where(IsActive)
            .GroupBy(l => l.BookId)
            .ToDictionary(g => g.Key, g => g.Count());
        return Task.FromResult(counts);
    }

    public Task<int> CountActiveForMemberAsync(int memberId, CancellationToken ct)
        => Task.FromResult(_items.Values.Count(l => l.MemberId == memberId && IsActive(l)));

    public Task<(IReadOnlyList<Loan> Items, int Total)> ForMemberAsync(
        int memberId,
        int page,
        int limit,
        CancellationToken ct)
    {
        var ordered = _items.Values
            .Where(l => l.MemberId == memberId)
            .OrderByDescending(l => l.CreatedUtc)
            .ThenByDescending(l => l.Id)
            .ToList();

        var total = ordered.Count;
        var items = ordered.Skip((page - 1) * limit).Take(limit).ToList();
        return Task.FromResult<(IReadOnlyList<Loan>, int)>((items, total));
    }

    public Task<Loan?> TryBorrowAsync(Loan loan, int totalCopies, CancellationToken ct)
    {
        // THE HARD THING: atomic check-and-insert so two concurrent callers
        // requesting the last available copy cannot both succeed.
        lock (_borrowGate)
        {
            var activeCopies = _items.Values.Count(l => l.BookId == loan.BookId && IsActive(l));
            if (activeCopies >= totalCopies)
            {
                return Task.FromResult<Loan?>(null);
            }

            var created = new Loan
            {
                Id = Interlocked.Increment(ref _nextId),
                BookId = loan.BookId,
                MemberId = loan.MemberId,
                Status = loan.Status,
                CreatedUtc = loan.CreatedUtc,
                DueUtc = loan.DueUtc
            };
            _items[created.Id] = created;
            return Task.FromResult<Loan?>(created);
        }
    }

    public Task UpdateAsync(Loan loan, CancellationToken ct)
    {
        _items[loan.Id] = loan;
        return Task.CompletedTask;
    }
}