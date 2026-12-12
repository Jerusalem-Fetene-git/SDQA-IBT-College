namespace SelamLibrary.Api.Domain;

public class User
{
    public int Id { get; init; }
    public string Phone { get; init; } = "";
    public string FullName { get; init; } = "";
    public string Role { get; init; } = "Member";
    public string PasswordHash { get; set; } = "";
    public DateTime CreatedUtc { get; init; }
}