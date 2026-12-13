using System.Net;
using System.Text.RegularExpressions;

namespace AddisEats.Api.Notifications;

public class TemplateRenderer
{
    private readonly string _templatesRoot;

    public TemplateRenderer(IWebHostEnvironment env)
    {
        var contentTemplates = Path.Combine(env.ContentRootPath, "Templates");
        _templatesRoot = Directory.Exists(contentTemplates)
            ? contentTemplates
            : Path.Combine(AppContext.BaseDirectory, "Templates");
    }

    public (string HtmlBody, string TextBody) RenderEmail(
        string templateName,
        string culture,
        IReadOnlyDictionary<string, string> values)
    {
        var htmlPath = Path.Combine(_templatesRoot, $"{templateName}.{culture}.html");
        var textPath = Path.Combine(_templatesRoot, $"{templateName}.{culture}.txt");

        var htmlTemplate = File.ReadAllText(htmlPath);
        var textTemplate = File.ReadAllText(textPath);

        foreach (var (key, rawValue) in values)
        {
            var token = "{{" + key + "}}";
            var noControl = StripControlChars(rawValue);

            var htmlSafe = WebUtility.HtmlEncode(noControl);
            var textSafe = StripHtmlTags(noControl);

            htmlTemplate = htmlTemplate.Replace(token, htmlSafe, StringComparison.Ordinal);
            textTemplate = textTemplate.Replace(token, textSafe, StringComparison.Ordinal);
        }

        return (htmlTemplate, textTemplate);
    }

    public static string SanitizeHeaderValue(string? value) =>
        StripControlChars(value).Trim();

    private static string StripControlChars(string? input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        return new string(input.Where(c => !char.IsControl(c)).ToArray());
    }

    private static string StripHtmlTags(string input) =>
        Regex.Replace(input, "<[^>]*>", string.Empty).Trim();
}