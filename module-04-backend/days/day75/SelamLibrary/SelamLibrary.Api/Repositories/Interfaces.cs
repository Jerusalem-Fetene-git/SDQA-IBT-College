using SelamLibrary.Api.Domain;
using SelamLibrary.Api.Dtos;

namespace SelamLibrary.Api.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id, CancellationToken ct);
    Task<User?> GetByPhoneAsync(string phone, CancellationToken ct);
    Task<bool> ExistsByPhoneAsync(string phone, CancellationToken ct);
    Task<User> AddAsync(User user, CancellationToken ct);
}

public interface IBranchRepository
{
    Task<Branch?> GetByIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Branch>> ListAsync(CancellationToken ct);
}

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> ExistsByIsbnAndBranchAsync(string isbn, int branchId, CancellationToken ct);
    Task<(IReadOnlyList<Book> Items, int Total)> SearchAsync(
        BookQuery query,
        IReadOnlyDictionary<int, Branch> branches,
        IReadOnlyDictionary<int, int> activeLoanCounts,
        int page,
        int limit,
        CancellationToken ct);
    Task<Book> AddAsync(Book book, CancellationToken ct);
}

public interface ILoanRepository
{
    Task<Loan?> GetByIdAsync(int id, CancellationToken ct);
    Task<int> CountActiveForBookAsync(int bookId, CancellationToken ct);
    Task<IReadOnlyDictionary<int, int>> GetActiveCountsByBookAsync(CancellationToken ct);
    Task<int> CountActiveForMemberAsync(int memberId, CancellationToken ct);
    Task<(IReadOnlyList<Loan> Items, int Total)> ForMemberAsync(int memberId, int page, int limit, CancellationToken ct);
    Task<Loan?> TryBorrowAsync(Loan loan, int totalCopies, CancellationToken ct);
    Task UpdateAsync(Loan loan, CancellationToken ct);
}

public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken token, CancellationToken ct);
    Task<RefreshToken?> GetAsync(string token, CancellationToken ct);
    Task UpdateAsync(RefreshToken token, CancellationToken ct);
}