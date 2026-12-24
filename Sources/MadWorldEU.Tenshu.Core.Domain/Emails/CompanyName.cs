using JetBrains.Annotations;
using MadWorldEU.Tenshu.DomainDrivenDevelopment;

namespace MadWorldEU.Tenshu.Emails;

/// <summary>The name of a company where an email address is used.</summary>
public sealed class CompanyName : ValueObject
{
    /// <summary>The maximum number of characters of a company name, after trimming.</summary>
    public const int MaxLength = 200;

    /// <summary>The company name, without leading or trailing whitespace.</summary>
    public string Value { get; }

    [UsedImplicitly]
    private CompanyName()
    {
        Value = null!;
    }
    
    private CompanyName(string value)
    {
        Value = value;
    }

    /// <summary>Creates a company name from user input.</summary>
    /// <param name="value">The company name. Leading and trailing whitespace is removed.</param>
    /// <returns>The validated company name.</returns>
    /// <exception cref="DomainException">The value is empty or longer than <see cref="MaxLength"/>.</exception>
    public static CompanyName Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("Company name cannot be empty.");
        }

        var trimmed = value.Trim();
        if (trimmed.Length > MaxLength)
        {
            throw new DomainException($"Company name cannot be longer than {MaxLength} characters.");
        }

        return new CompanyName(trimmed);
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
