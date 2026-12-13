namespace AddisEats.Api.Storage;

public class LocalFileStorage : IFileStorage
{
    private readonly string _rootPath;

    public LocalFileStorage(IWebHostEnvironment env, IConfiguration config)
    {
        var configured = config["Storage:RootPath"];
        _rootPath = string.IsNullOrWhiteSpace(configured)
            ? Path.GetFullPath(Path.Combine(env.ContentRootPath, "..", "addiseats-uploads"))
            : Path.GetFullPath(configured);

        Directory.CreateDirectory(_rootPath);
    }

    public async Task<string> SaveAsync(Stream content, string storedName, CancellationToken ct)
    {
        var fullPath = ResolveSafePath(storedName);
        await using var fileStream = new FileStream(
            fullPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true);

        await content.CopyToAsync(fileStream, ct);
        return storedName;
    }

    public Task<Stream?> OpenAsync(string storedName, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var fullPath = ResolveSafePath(storedName);
        if (!File.Exists(fullPath))
            return Task.FromResult<Stream?>(null);

        Stream stream = new FileStream(
            fullPath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 81920,
            useAsync: true);

        return Task.FromResult<Stream?>(stream);
    }

    public Task DeleteAsync(string storedName, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var fullPath = ResolveSafePath(storedName);
        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }

    private string ResolveSafePath(string storedName)
    {
        var rootWithSeparator = _rootPath.EndsWith(Path.DirectorySeparatorChar)
            ? _rootPath
            : _rootPath + Path.DirectorySeparatorChar;

        var fullPath = Path.GetFullPath(Path.Combine(_rootPath, storedName));
        if (!fullPath.StartsWith(rootWithSeparator, StringComparison.Ordinal))
            throw new InvalidOperationException("INVALID_PATH");

        return fullPath;
    }
    // In Storage/LocalFileStorage.cs:
    public Task<IReadOnlyList<StoredFileInfo>> ListFilesAsync(CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var items = Directory
            .EnumerateFiles(_rootPath)
            .Select(path => new FileInfo(path))
            .Select(fi => new StoredFileInfo(fi.Name, fi.CreationTimeUtc))
            .ToList();

        return Task.FromResult<IReadOnlyList<StoredFileInfo>>(items);
    }
}