using System.Text.Json;
using System.Text.Json.Serialization;
using AddisEats.Api.Notifications;

namespace AddisEats.Api.Ai;

public static class AiOutputValidator
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private sealed class AiClassificationPayload
    {
        [JsonPropertyName("category")]
        public string? Category { get; set; }

        [JsonPropertyName("confidence")]
        public double Confidence { get; set; }
    }

    public static Result<Classification> Validate(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return Result<Classification>.Fail("AI_UNPARSEABLE", "Empty response from model.");

        // 1. Strip markdown code fences and surrounding prose preambles
        var json = ExtractJsonBlock(raw);

        // 2. Deserialize JSON safely
        if (!TryDeserialize<AiClassificationPayload>(json, out var parsed) || parsed is null)
            return Result<Classification>.Fail("AI_UNPARSEABLE", "Could not read the response.");

        // 3. Coerce unknown or numeric invented categories to Other
        if (string.IsNullOrWhiteSpace(parsed.Category) ||
            int.TryParse(parsed.Category, out _) ||
            !Enum.TryParse<ComplaintCategory>(parsed.Category.Trim(), ignoreCase: true, out var cat) ||
            !Enum.IsDefined(cat))
        {
            cat = ComplaintCategory.Other;
        }

        // 4. Clamp missing, NaN, negative, or absurd confidence values to [0.0, 1.0]
        var confidence = double.IsNaN(parsed.Confidence) || double.IsInfinity(parsed.Confidence)
            ? 0d
            : Math.Clamp(parsed.Confidence, 0d, 1d);

        return Result<Classification>.Ok(new Classification(cat, confidence));
    }

    public static string ExtractJsonBlock(string raw)
    {
        var trimmed = raw.Trim();

        // Remove ```json ... ``` or ``` ... ``` fences if present
        if (trimmed.StartsWith("```", StringComparison.Ordinal))
        {
            var firstNewLine = trimmed.IndexOf('\n');
            if (firstNewLine >= 0)
                trimmed = trimmed[(firstNewLine + 1)..];
            var lastFence = trimmed.LastIndexOf("```", StringComparison.Ordinal);
            if (lastFence >= 0)
                trimmed = trimmed[..lastFence];
            trimmed = trimmed.Trim();
        }

        // Extract first JSON object { ... } if preceded/followed by prose
        var start = trimmed.IndexOf('{');
        var end = trimmed.LastIndexOf('}');
        if (start >= 0 && end > start)
            return trimmed[start..(end + 1)];

        return trimmed;
    }

    private static bool TryDeserialize<T>(string json, out T? result)
    {
        try
        {
            result = JsonSerializer.Deserialize<T>(json, JsonOptions);
            return result is not null;
        }
        catch (JsonException)
        {
            result = default;
            return false;
        }
    }
}