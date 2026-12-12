namespace SelamLibrary.Api.Domain;

public enum LoanStatus
{
    Requested,
    Approved,
    CheckedOut,
    Returned,
    Cancelled,
    Overdue
}

public class Loan
{
    public int Id { get; init; }
    public int BookId { get; init; }
    public int MemberId { get; init; }
    public LoanStatus Status { get; set; } = LoanStatus.Requested;
    public DateTime CreatedUtc { get; init; }
    public DateTime DueUtc { get; set; }
    public DateTime? ReturnedUtc { get; set; }
    public DateTime? CancelledUtc { get; set; }
}