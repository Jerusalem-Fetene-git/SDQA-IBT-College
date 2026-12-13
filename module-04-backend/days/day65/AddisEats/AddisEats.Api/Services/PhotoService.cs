using AddisEats.Api.Models;
using AddisEats.Api.Storage;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Services;

public record PhotoValidationError(string Code, string Message, int StatusCode);

public record PhotoUploadResult(StoredPhoto? Photo, PhotoValidationError? Error)
{
    public bool Succeeded => Photo is not null && Error is null;
}

public class PhotoService
{
    private const long MaxBytes = 5 * 1024 * 1024; // 5 MB

    private static readonly Dictionary<string, string> AllowedExtensionsToContentType =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".png"] = "image/png",
            [".webp"] = "image/webp"
        };

    private static readonly HashSet<string> AllowedDeclaredContentTypes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

    private readonly IFileStorage _storage;

    public PhotoService(IFileStorage storage)
    {
        _storage = storage;
    }

    public async Task<PhotoUploadResult> SavePhotoAsync(IFormFile? file, string? caption, CancellationToken ct)
    {
        if (file is null)
            return Fail("FILE_REQUIRED", "No file was uploaded under the 'file' form field.", 400);

        if (file.Length == 0)
            return Fail("FILE_EMPTY", "The file is empty.", 400);

        if (file.Length > MaxBytes)
            return Fail("FILE_TOO_LARGE", "Maximum size is 5 MB.", 400);

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensionsToContentType.TryGetValue(ext, out var verifiedContentType))
            return Fail("FILE_TYPE_NOT_ALLOWED", "Only JPEG, PNG and WebP images are accepted.", 400);

        if (string.IsNullOrWhiteSpace(file.ContentType) || !AllowedDeclaredContentTypes.Contains(file.ContentType))
            return Fail("FILE_CONTENT_TYPE_NOT_ALLOWED", "Declared content type must be image/jpeg, image/png, or image/webp.", 400);

        await using var stream = file.OpenReadStream();
        if (!await FileSignature.IsValidAsync(stream, ext, ct))
            return Fail("FILE_SIGNATURE_INVALID", "File contents do not match the declared image format.", 400);

        var storedName = $"{Guid.NewGuid():N}{ext}";
        await _storage.SaveAsync(stream, storedName, ct);

        var photo = new StoredPhoto
        {
            StoredName = storedName,
            OriginalName = Path.GetFileName(file.FileName),
            VerifiedContentType = verifiedContentType, // Verified from allowed extension + magic bytes
            SizeBytes = file.Length,
            Caption = string.IsNullOrWhiteSpace(caption) ? null : caption.Trim()[..Math.Min(caption.Trim().Length, 200)],
            UploadedAtUtc = DateTime.UtcNow
        };

        return new PhotoUploadResult(photo, null);
    }

    public Task<Stream?> OpenPhotoAsync(StoredPhoto photo, CancellationToken ct) =>
        _storage.OpenAsync(photo.StoredName, ct);

    public Task DeletePhotoAsync(string? storedName, CancellationToken ct) =>
        string.IsNullOrWhiteSpace(storedName) ? Task.CompletedTask : _storage.DeleteAsync(storedName, ct);

    private static PhotoUploadResult Fail(string code, string message, int status) =>
        new(null, new PhotoValidationError(code, message, status));
}