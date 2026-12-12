using SelamLibrary.Api.Common;
using SelamLibrary.Api.Domain;
using SelamLibrary.Api.Dtos;
using SelamLibrary.Api.Repositories;

namespace SelamLibrary.Api.Services;

public interface IBookService
{
    Task<Result<IReadOnlyList<BranchDto>>> ListBranchesAsync(CancellationToken ct);
    Task<Result<PagedResult<BookDto>>> SearchAsync(BookQuery query, CancellationToken ct);
    Task<Result<BookDto>> GetByIdAsync(int id, CancellationToken ct);
    Task<Result<BookDto>> CreateAsync(CreateBookRequest req, CancellationToken ct);
}

public sealed class BookService : IBookService
{
    private readonly IBookRepository _books;
    private readonly IBranchRepository _branches;
    private readonly ILoanRepository _loans;
    private readonly ILogger<BookService> _log;

    public BookService(
        IBookRepository books,
        IBranchRepository branches,
        ILoanRepository loans,
        ILogger<BookService> log)
    {
        _books = books;
        _branches = branches;
        _loans = loans;
        _log = log;
    }

    public async Task<Result<IReadOnlyList<BranchDto>>> ListBranchesAsync(CancellationToken ct)
    {
        var branches = await _branches.ListAsync(ct);
        return Result<IReadOnlyList<BranchDto>>.Ok(branches.Select(b => b.ToDto()).ToList());
    }

    public async Task<Result<PagedResult<BookDto>>> SearchAsync(BookQuery query, CancellationToken ct)
    {
        var page = Math.Max(query.Page, 1);
        var limit = Math.Clamp(query.Limit, 1, 100);

        var branchList = await _branches.ListAsync(ct);
        var branchMap = branchList.ToDictionary(b => b.Id);
        var activeCounts = await _loans.GetActiveCountsByBookAsync(ct);

        var (items, total) = await _books.SearchAsync(query, branchMap, activeCounts, page, limit, ct);

        var dtos = items.Select(book =>
        {
            var branch = branchMap[book.BranchId];
            activeCounts.TryGetValue(book.Id, out var active);
            return book.ToDto(branch, active);
        }).ToList();

        return Result<PagedResult<BookDto>>.Ok(new PagedResult<BookDto>(dtos, page, limit, total));
    }

    public async Task<Result<BookDto>> GetByIdAsync(int id, CancellationToken ct)
    {
        var book = await _books.GetByIdAsync(id, ct);
        if (book is null)
            return Result<BookDto>.Fail(Errors.BookNotFound);

        var branch = await _branches.GetByIdAsync(book.BranchId, ct);
        var active = await _loans.CountActiveForBookAsync(book.Id, ct);
        return Result<BookDto>.Ok(book.ToDto(branch!, active));
    }

    public async Task<Result<BookDto>> CreateAsync(CreateBookRequest req, CancellationToken ct)
    {
        var branch = await _branches.GetByIdAsync(req.BranchId, ct);
        if (branch is null)
            return Result<BookDto>.Fail(Errors.BranchNotFound);

        if (await _books.ExistsByIsbnAndBranchAsync(req.Isbn.Trim(), req.BranchId, ct))
            return Result<BookDto>.Fail(Errors.DuplicateIsbn);

        var book = new Book
        {
            Isbn = req.Isbn.Trim(),
            Title = req.Title.Trim(),
            Author = req.Author.Trim(),
            Category = req.Category.Trim(),
            BranchId = req.BranchId,
            TotalCopies = req.TotalCopies,
            CreatedUtc = DateTime.UtcNow
        };

        var created = await _books.AddAsync(book, ct);
        _log.LogInformation("Added BookId={BookId} to BranchId={BranchId}", created.Id, created.BranchId);
        return Result<BookDto>.Ok(created.ToDto(branch, 0));
    }
}