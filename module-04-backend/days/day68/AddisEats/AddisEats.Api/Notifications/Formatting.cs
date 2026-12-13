using System.Globalization;
using System.Text.RegularExpressions;

namespace AddisEats.Api.Notifications;

public static partial class Formatting
{
    private static readonly TimeZoneInfo AddisTimeZone = ResolveAddisTimeZone();

    public static string FormatEtb(decimal amount) =>
        $"{amount.ToString("N2", CultureInfo.InvariantCulture)} ETB";

    public static DateTime ToAddisLocal(DateTime utcTime)
    {
        var utc = utcTime.Kind == DateTimeKind.Utc
            ? utcTime
            : DateTime.SpecifyKind(utcTime, DateTimeKind.Utc);
        return TimeZoneInfo.ConvertTimeFromUtc(utc, AddisTimeZone);
    }

    public static string FormatAddisTimestamp(DateTime utcTime)
    {
        var local = ToAddisLocal(utcTime);
        return local.ToString("HH:mm, d MMMM yyyy", CultureInfo.InvariantCulture);
    }

    public static string FormatAddisClock(DateTime utcTime) =>
        ToAddisLocal(utcTime).ToString("HH:mm", CultureInfo.InvariantCulture);

    public static string FormatOrderReference(DateTime utcTime, int orderId)
    {
        var local = ToAddisLocal(utcTime);
        return $"AE-{local:yyyy}-{orderId:D4}";
    }

    /// <summary>
    /// Normalises Ethiopian 09..., 07..., 251..., or +251... phone numbers into +2519... / +2517...
    /// </summary>
    public static string? NormalizeEthiopianPhone(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;
        var digits = Regex.Replace(raw.Trim(), @"[\s\-\(\)]", string.Empty);

        if (Regex.IsMatch(digits, @"^\+251[79]\d{8}$"))
            return digits;
        if (Regex.IsMatch(digits, @"^251[79]\d{8}$"))
            return "+" + digits;
        if (Regex.IsMatch(digits, @"^0[79]\d{8}$"))
            return "+251" + digits[1..];

        return null;
    }

    public static bool ContainsNonGsmCharacters(string text) =>
        text.Any(c => c > 127);

    private static TimeZoneInfo ResolveAddisTimeZone()
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa"); }
        catch (TimeZoneNotFoundException) { return TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time"); }
    }
}