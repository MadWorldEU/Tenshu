using JetBrains.Annotations;
using MadWorldEU.Tenshu.DomainDrivenDevelopment;

namespace MadWorldEU.Tenshu.Common;

public sealed class UserId : ValueObject
{
    public Guid Value { get; }

    [UsedImplicitly]
    private UserId()
    {
        Value = Guid.Empty;
    }

    private UserId(Guid value)
    {
        Value = value;
    }

    public static UserId Create(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new DomainException("User id cannot be empty.");
        }

        return new UserId(value);
    }
    
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}