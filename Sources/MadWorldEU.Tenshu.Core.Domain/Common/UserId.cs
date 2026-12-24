using JetBrains.Annotations;
using MadWorldEU.Tenshu.DomainDrivenDevelopment;

namespace MadWorldEU.Tenshu.Common;

/// <summary>The identifier of a user of Tenshu.</summary>
public sealed class UserId : ValueObject
{
    /// <summary>The user's id. Never <see cref="Guid.Empty"/>.</summary>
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

    /// <summary>Creates a user id.</summary>
    /// <param name="value">The user's id.</param>
    /// <returns>The user id.</returns>
    /// <exception cref="DomainException">The value is <see cref="Guid.Empty"/>.</exception>
    public static UserId Create(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new DomainException("User id cannot be empty.");
        }

        return new UserId(value);
    }
    
    /// <inheritdoc />
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}