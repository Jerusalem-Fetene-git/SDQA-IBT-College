using System.Collections.Concurrent;
using SelamLibrary.Api.Domain;
using SelamLibrary.Api.Dtos;

namespace SelamLibrary.Api.Repositories.InMemory;

public sealed class InMemoryBookRepository : IBookRepository
{
    private readonly ConcurrentDictionary<int, Book> _items = new();
    private int _nextId;

    public InMemoryBookRepository()
    {
        foreach (var book in Seed.Books())
        {
            _items[book.Id] = book;
            if (book.Id > _nextId) _nextId = book.Id;
        }
    }

    public Task<Book?> GetByIdAsync(int id, CancellationToken ct)
        => Task.FromResult(_items.GetValueOrDefault(id));

    public Task<bool> ExistsByIsbnAndBranchAsync(string isbn, int branchId, CancellationToken ct)
        => Task.FromResult(_items.Values.Any(b =>
            b.BranchId == branchId &&
            string.Equals(b.Isbn, isbn, StringComparison.OrdinalIgnoreCase)));

    public Task<(IReadOnlyList<Book> Items, int Total)> SearchAsync(
        BookQuery query,
        IReadOnlyDictionary<int, Branch> branches,
        IReadOnlyDictionary<int, int> activeLoanCounts,
        int page,
        int limit,
        CancellationToken ct)
    {
        IEnumerable<Book> q = _items.Values;

        if (!string.IsNullOrWhiteSpace(query.Area))
        {
            var area = query.Area.Trim();
            q = q.Where(b => branches.TryGetValue(b.BranchId, out var br) &&
                             string.Equals(br.Area, area, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            var cat = query.Category.Trim();
            q = q.Where(b => string.Equals(b.Category, cat, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            q = q.Where(b => b.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                             b.Author.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (query.AvailableOnly == true)
        {
            q = q.Where(b =>
            {
                activeLoanCounts.TryGetValue(b.Id, out var active);
                return b.TotalCopies - active > 0;
            });
        }

        var ordered = q.OrderBy(b => b.Title).ThenBy(b => b.Id).ToList();
        var total = ordered.Count;
        var items = ordered.Skip((page - 1) * limit).Take(limit).ToList();

        return Task.FromResult<(IReadOnlyList<Book>, int)>((items, total));
    }

    public Task<Book> AddAsync(Book book, CancellationToken ct)
    {
        var created = new Book
        {
            Id = Interlocked.Increment(ref _nextId),
            Isbn = book.Isbn,
            Title = book.Title,
            Author = book.Author,
            Category = book.Category,
            BranchId = book.BranchId,
            TotalCopies = book.TotalCopies,
            CreatedUtc = book.CreatedUtc
        };
        _items[created.Id] = created;
        return Task.FromResult(created);
    }
}