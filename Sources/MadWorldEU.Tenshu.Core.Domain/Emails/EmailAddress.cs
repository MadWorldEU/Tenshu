using System.Net.Mail;
using JetBrains.Annotations;
using MadWorldEU.Tenshu.DomainDrivenDevelopment;

namespace MadWorldEU.Tenshu.Emails;

/// <summary>A valid email address, stored in lowercase.</summary>
public sealed class EmailAddress : ValueObject
{
    /// <summary>The maximum number of characters of an email address, the limit of the SMTP standard (RFC 5321).</summary>
    public const int MaxLength = 254;

    /// <summary>The email address in lowercase.</summary>
    public string Value { get; }

    [UsedImplicitly]
    private EmailAddress()
    {
        Value = null!;
    }
    
    private EmailAddress(string value)
    {
        Value = value;
    }

    /// <summary>Creates an email address from user input.</summary>
    /// <param name="value">The email address. Leading and trailing whitespace is removed and it is stored in lowercase.</param>
    /// <returns>The validated email address.</returns>
    /// <exception cref="DomainException">The value is empty, longer than <see cref="MaxLength"/> or not a valid email address.</exception>
    public static EmailAddress Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("Email address cannot be empty.");
        }

        var trimmed = value.Trim();
        if (trimmed.Length > MaxLength)
        {
            throw new DomainException($"Email address cannot be longer than {MaxLength} characters.");
        }

        // MailAddress also accepts display-name forms like "Name <a@b.com>", so require
        // that the parsed address is exactly the input, and that the domain has a dot.
        if (!MailAddress.TryCreate(trimmed, out var mailAddress)
            || mailAddress.Address != trimmed
            || !mailAddress.Host.Contains('.'))
        {
            throw new DomainException("Email address is not valid.");
        }

        return new EmailAddress(trimmed.ToLowerInvariant());
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
