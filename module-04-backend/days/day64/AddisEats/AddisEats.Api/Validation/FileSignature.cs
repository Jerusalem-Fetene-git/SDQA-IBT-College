namespace AddisEats.Api.Validation;

public static class FileSignature
{
    private static readonly Dictionary<string, byte[][]> Signatures = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = new[] { new byte[] { 0xFF, 0xD8, 0xFF } },
        [".jpeg"] = new[] { new byte[] { 0xFF, 0xD8, 0xFF } },
        [".png"] = new[] { new byte[] { 0x89, 0x50, 0x4E, 0x47 } },
        [".webp"] = new[] { new byte[] { 0x52, 0x49, 0x46, 0x46 } } // RIFF
    };

    private static readonly byte[] WebpMarker = { 0x57, 0x45, 0x42, 0x50 }; // "WEBP" at offset 8

    public static async Task<bool> IsValidAsync(Stream stream, string ext, CancellationToken ct)
    {
        if (!Signatures.TryGetValue(ext, out var allowedSignatures))
            return false;

        var header = new byte[12];
        var bytesRead = await stream.ReadAsync(header.AsMemory(0, header.Length), ct);
        stream.Position = 0; // CRITICAL: rewind before saving to storage

        var matchesPrefix = allowedSignatures.Any(sig =>
            bytesRead >= sig.Length && header.Take(sig.Length).SequenceEqual(sig));

        if (!matchesPrefix)
            return false;

        if (ext.Equals(".webp", StringComparison.OrdinalIgnoreCase))
            return bytesRead >= 12 && header.Skip(8).Take(4).SequenceEqual(WebpMarker);

        return true;
    }
}