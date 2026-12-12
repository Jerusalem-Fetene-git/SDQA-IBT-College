using System.ComponentModel.DataAnnotations;

namespace SelamLibrary.Api.Dtos;

public record CreateLoanRequest
{
    /// <example>2</example>
    [Range(1, int.MaxValue)]
    public int BookId { get; init; }
}

public record LoanDto(
    int Id,
    string Reference,
    string Status,
    string BookTitle,
    string BranchArea,
    string MemberName,
    DateTime CreatedUtc,
    DateTime DueUtc,
    DateTime? ReturnedUtc,
    DateTime? CancelledUtc);

public record LoanQuery
{
    /// <example>1</example>
    public int Page { get; init; } = 1;

    /// <example>20</example>
    public int Limit { get; init; } = 20;
}