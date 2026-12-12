namespace SelamLibrary.Api.Domain;

public class Book
{
    public int Id { get; init; }
    public string Isbn { get; init; } = "";
    public string Title { get; init; } = "";
    public string Author { get; init; } = "";
    public string Category { get; init; } = "";
    public int BranchId { get; init; }
    public int TotalCopies { get; init; }
    public DateTime CreatedUtc { get; init; }
}