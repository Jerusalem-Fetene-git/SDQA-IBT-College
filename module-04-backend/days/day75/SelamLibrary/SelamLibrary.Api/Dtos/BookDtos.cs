using System.ComponentModel.DataAnnotations;

namespace SelamLibrary.Api.Dtos;

public record BookDto(
    int Id,
    string Isbn,
    string Title,
    string Author,
    string Category,
    string BranchName,
    string BranchArea,
    int TotalCopies,
    int AvailableCopies);

public record BookQuery
{
    /// <example>Bole</example>
    [MaxLength(50)]
    public string? Area { get; init; }

    /// <example>Fiction</example>
    [MaxLength(50)]
    public string? Category { get; init; }

    /// <example>Oromay</example>
    [MaxLength(100)]
    public string? Search { get; init; }

    /// <example>true</example>
    public bool? AvailableOnly { get; init; }

    /// <example>1</example>
    public int Page { get; init; } = 1;

    /// <example>20</example>
    public int Limit { get; init; } = 20;
}

public record CreateBookRequest
{
    /// <example>978-99944-0-001-2</example>
    [Required, MinLength(5), MaxLength(25)]
    public string Isbn { get; init; } = "";

    /// <example>Yebedel Kassa</example>
    [Required, MinLength(2), MaxLength(150)]
    public string Title { get; init; } = "";

    /// <example>Bewketu Seyoum</example>
    [Required, MinLength(2), MaxLength(100)]
    public string Author { get; init; } = "";

    /// <example>Fiction</example>
    [Required, MinLength(2), MaxLength(50)]
    public string Category { get; init; } = "";

    /// <example>1</example>
    [Range(1, int.MaxValue)]
    public int BranchId { get; init; }

    /// <example>3</example>
    [Range(1, 100)]
    public int TotalCopies { get; init; }
}