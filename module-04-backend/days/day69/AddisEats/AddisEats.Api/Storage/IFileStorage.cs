namespace AddisEats.Api.Storage;

public interface IFileStorage
{
    // In Storage/IFileStorage.cs:
    public record StoredFileInfo(string StoredName, DateTime CreatedAtUtc);
    Task<string> SaveAsync(Stream content, string storedName, CancellationToken ct);
    Task<Stream?> OpenAsync(string storedName, CancellationToken ct);
    Task DeleteAsync(string storedName, CancellationToken ct);
    Task<IReadOnlyList<StoredFileInfo>> ListFilesAsync(CancellationToken ct);
}
