namespace MadWorldEU.Tenshu.DomainDrivenDevelopment;

/// <summary>
/// An immutable object defined only by its attributes. Two value objects are equal when
/// all components returned by <see cref="GetEqualityComponents"/> are equal.
/// </summary>
/// <remarks>
/// For simple value objects a C# <c>record</c> gives the same semantics for free;
/// use this base class when equality needs custom components (e.g. case-insensitive text).
/// </remarks>
public abstract class ValueObject : IEquatable<ValueObject>
{
    /// <summary>Returns the values that together define this value object, in a fixed order.</summary>
    /// <returns>The components compared by <see cref="Equals(ValueObject?)"/> and <see cref="GetHashCode"/>.</returns>
    protected abstract IEnumerable<object?> GetEqualityComponents();

    /// <inheritdoc />
    public bool Equals(ValueObject? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return GetType() == other.GetType() && GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is ValueObject other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(GetType());
        foreach (var component in GetEqualityComponents())
        {
            hash.Add(component);
        }

        return hash.ToHashCode();
    }

    /// <summary>Returns whether both value objects have the same type and equality components.</summary>
    public static bool operator ==(ValueObject? left, ValueObject? right) => Equals(left, right);

    /// <summary>Returns whether the value objects differ in type or equality components.</summary>
    public static bool operator !=(ValueObject? left, ValueObject? right) => !Equals(left, right);
}
