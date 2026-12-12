using Microsoft.AspNetCore.Identity;
using SelamLibrary.Api.Domain;

namespace SelamLibrary.Api.Repositories.InMemory;

public static class Seed
{
    public static IReadOnlyList<Branch> Branches() =>
    [
        new Branch { Id = 1, Name = "Selam Library Bole", Area = "Bole" },
        new Branch { Id = 2, Name = "Selam Library Piassa", Area = "Piassa" },
        new Branch { Id = 3, Name = "Selam Library Kazanchis", Area = "Kazanchis" }
    ];

    public static IReadOnlyList<User> Users(IPasswordHasher<User> hasher)
    {
        var now = DateTime.UtcNow.AddDays(-10);
        var users = new List<User>
        {
            new() { Id = 1, Phone = "0911223344", FullName = "Abebe Bikila", Role = "Member", CreatedUtc = now },
            new() { Id = 2, Phone = "0911556677", FullName = "Tigist Haile", Role = "Member", CreatedUtc = now },
            new() { Id = 3, Phone = "0911889900", FullName = "Mekdes Tadesse", Role = "Librarian", CreatedUtc = now },
            new() { Id = 4, Phone = "0911334455", FullName = "Dawit Kebede", Role = "Librarian", CreatedUtc = now }
        };

        foreach (var u in users)
        {
            var password = u.Role == "Librarian" ? "Librarian@2026!" : "Library@2026!";
            u.PasswordHash = hasher.HashPassword(u, password);
        }

        return users;
    }

    public static IReadOnlyList<Book> Books()
    {
        var now = DateTime.UtcNow.AddDays(-30);
        return
        [
            new Book { Id = 1, Isbn = "978-99944-1-001-1", Title = "Fikir Eske Mekabir", Author = "Haddis Alemayehu", Category = "Fiction", BranchId = 1, TotalCopies = 2, CreatedUtc = now },
            new Book { Id = 2, Isbn = "978-99944-1-002-8", Title = "Oromay", Author = "Baalu Girma", Category = "Fiction", BranchId = 2, TotalCopies = 1, CreatedUtc = now },
            new Book { Id = 3, Isbn = "978-99944-1-003-5", Title = "Dertogada", Author = "Yismake Worku", Category = "Fiction", BranchId = 1, TotalCopies = 3, CreatedUtc = now },
            new Book { Id = 4, Isbn = "978-0-13-235088-4", Title = "Clean Code", Author = "Robert C. Martin", Category = "Technology", BranchId = 1, TotalCopies = 2, CreatedUtc = now },
            new Book { Id = 5, Isbn = "978-1-4493-7332-0", Title = "Designing Data-Intensive Applications", Author = "Martin Kleppmann", Category = "Technology", BranchId = 3, TotalCopies = 1, CreatedUtc = now },
            new Book { Id = 6, Isbn = "978-0-8214-1449-1", Title = "A History of Modern Ethiopia", Author = "Bahru Zewde", Category = "History", BranchId = 2, TotalCopies = 2, CreatedUtc = now },
            new Book { Id = 7, Isbn = "978-0-6797-2203-8", Title = "The Emperor", Author = "Ryszard Kapuscinski", Category = "History", BranchId = 3, TotalCopies = 1, CreatedUtc = now },
            new Book { Id = 8, Isbn = "978-99944-1-008-0", Title = "Governing Ethiopia", Author = "Mesfin Wolde-Mariam", Category = "Politics", BranchId = 1, TotalCopies = 2, CreatedUtc = now }
        ];
    }

    public static IReadOnlyList<Loan> Loans()
    {
        var now = DateTime.UtcNow;
        return
        [
            new Loan
            {
                Id = 1,
                BookId = 1,
                MemberId = 1,
                Status = LoanStatus.Requested,
                CreatedUtc = now.AddHours(-3),
                DueUtc = now.AddDays(14)
            },
            new Loan
            {
                Id = 2,
                BookId = 3,
                MemberId = 2,
                Status = LoanStatus.CheckedOut,
                CreatedUtc = now.AddDays(-2),
                DueUtc = now.AddDays(12)
            }
        ];
    }
}