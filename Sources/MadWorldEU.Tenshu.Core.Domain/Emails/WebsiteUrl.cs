using JetBrains.Annotations;
using MadWorldEU.Tenshu.DomainDrivenDevelopment;

namespace MadWorldEU.Tenshu.Emails;

/// <summary>The absolute http or https URL of a company's website.</summary>
public sealed class WebsiteUrl : ValueObject
{
    /// <summary>The maximum number of characters of a website URL, after trimming.</summary>
    public const int MaxLength = 2048;

    /// <summary>The URL in normalized form, for example with a lowercase host.</summary>
    public string Value { get; }

    [UsedImplicitly]
    private WebsiteUrl()
    {
        Value = null!;
    }
    
    private WebsiteUrl(string value)
    {
        Value = value;
    }

    /// <summary>Creates a website URL from user input.</summary>
    /// <param name="value">The URL, including <c>http://</c> or <c>https://</c>. Leading and trailing whitespace is removed.</param>
    /// <returns>The validated, normalized website URL.</returns>
    /// <exception cref="DomainException">The value is empty, longer than <see cref="MaxLength"/> or not an absolute http or https URL.</exception>
    public static WebsiteUrl Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("Website URL cannot be empty.");
        }

        var trimmed = value.Trim();
        if (trimmed.Length > MaxLength)
        {
            throw new DomainException($"Website URL cannot be longer than {MaxLength} characters.");
        }

        if (!Uri.TryCreate(trimmed, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new DomainException("Website URL must be a valid absolute http or https URL.");
        }

        return new WebsiteUrl(uri.AbsoluteUri);
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
