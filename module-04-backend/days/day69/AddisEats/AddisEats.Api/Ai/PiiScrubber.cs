using System.Text.RegularExpressions;

namespace AddisEats.Api.Ai;

public record ScrubResult(string SanitizedText, int OriginalLength, int SanitizedLength, int RedactedCount);

public static partial class PiiScrubber
{
    // Matches Ethiopian phones (+251..., 251..., 09..., 07...) with optional spaces/hyphens
    private static readonly Regex PhoneRegex = new(
        @"(?:\+?251[\s\-]?|0)[79]\d(?:[\s\-]?\d){7}\b",
        RegexOptions.Compiled);

    private static readonly Regex EmailRegex = new(
        @"[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}",
        RegexOptions.Compiled);

    private static readonly Regex PaymentRefRegex = new(
        @"\b(?:TB|CBE|TXN)[\-_]?\d{4,}\b",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex AddressLineRegex = new(
        @"\b(?:at|near|around|to)\s+(?:[A-Z][a-z]+\s?){1,3}(?:subcity|woreda|kebele|road|street|mall|square|area|bole|kazanchis|piassa|sarbet|cmc|ayat|gerji)\b",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static ScrubResult Scrub(string input)
    {
        var redactions = 0;
        var text = input;

        text = ReplaceAndCount(PhoneRegex, text, "[PHONE]", ref redactions);
        text = ReplaceAndCount(EmailRegex, text, "[EMAIL]", ref redactions);
        text = ReplaceAndCount(PaymentRefRegex, text, "[PAYMENT_REF]", ref redactions);
        text = ReplaceAndCount(AddressLineRegex, text, "[ADDRESS]", ref redactions);

        return new ScrubResult(text.Trim(), input.Length, text.Trim().Length, redactions);
    }

    private static string ReplaceAndCount(Regex regex, string source, string replacement, ref int count)
    {
        var matches = regex.Matches(source);
        if (matches.Count == 0) return source;
        count += matches.Count;
        return regex.Replace(source, replacement);
    }
}