using JetBrains.Annotations;
using MadWorldEU.Tenshu.DomainDrivenDevelopment;

namespace MadWorldEU.Tenshu.Emails;

public sealed class WebsiteUrl : ValueObject
{
    public const int MaxLength = 2048;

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

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
