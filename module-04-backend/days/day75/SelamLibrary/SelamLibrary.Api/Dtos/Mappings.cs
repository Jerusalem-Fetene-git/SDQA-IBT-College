using SelamLibrary.Api.Domain;

namespace SelamLibrary.Api.Dtos;

public static class Mappings
{
    public static BranchDto ToDto(this Branch b)
        => new(b.Id, b.Name, b.Area);

    public static BookDto ToDto(this Book book, Branch branch, int activeLoans)
        => new(
            book.Id,
            book.Isbn,
            book.Title,
            book.Author,
            book.Category,
            branch.Name,
            branch.Area,
            book.TotalCopies,
            Math.Max(0, book.TotalCopies - activeLoans));

    public static LoanDto ToDto(this Loan loan, Book book, Branch branch, User member)
        => new(
            loan.Id,
            $"LN-{loan.CreatedUtc:yyyy}-{loan.Id:D4}",
            loan.Status.ToString(),
            book.Title,
            branch.Area,
            member.FullName,
            loan.CreatedUtc,
            loan.DueUtc,
            loan.ReturnedUtc,
            loan.CancelledUtc);
}