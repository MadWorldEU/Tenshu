using System.ComponentModel.DataAnnotations;

namespace MadWorldEU.Tenshu.Pages.Emails;

/// <summary>
/// Accepts an absolute http or https URL, like the domain does. Without a scheme <c>https://</c> is assumed,
/// so "acme.com" is valid and is sent as "https://acme.com".
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class WebsiteUrlAttribute() : ValidationAttribute("Enter a website like acme.com or https://acme.com.")
{
    /// <inheritdoc />
    public override bool IsValid(object? value) =>
        // An empty value is left to [Required].
        value is not string text || string.IsNullOrWhiteSpace(text) || TryNormalize(text, out _);

    /// <summary>Returns the full URL, adding <c>https://</c> when no scheme was typed.</summary>
    /// <param name="value">The website as typed.</param>
    public static string Normalize(string value) => TryNormalize(value, out var url) ? url : value.Trim();

    private static bool TryNormalize(string value, out string url)
    {
        var trimmed = value.Trim();
        var candidate = trimmed.Contains("://", StringComparison.Ordinal) ? trimmed : $"https://{trimmed}";

        if (Uri.TryCreate(candidate, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
        {
            url = candidate;
            return true;
        }

        url = "";
        return false;
    }
}
