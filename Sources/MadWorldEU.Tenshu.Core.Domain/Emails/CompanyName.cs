using JetBrains.Annotations;
using MadWorldEU.Tenshu.DomainDrivenDevelopment;

namespace MadWorldEU.Tenshu.Emails;

public sealed class CompanyName : ValueObject
{
    public const int MaxLength = 200;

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

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
