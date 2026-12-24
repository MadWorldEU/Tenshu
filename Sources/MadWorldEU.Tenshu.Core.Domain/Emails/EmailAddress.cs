using System.Net.Mail;
using JetBrains.Annotations;
using MadWorldEU.Tenshu.DomainDrivenDevelopment;

namespace MadWorldEU.Tenshu.Emails;

public sealed class EmailAddress : ValueObject
{
    public const int MaxLength = 254;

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

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
