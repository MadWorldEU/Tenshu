namespace MadWorldEU.Tenshu.DomainDrivenDevelopment;

/// <summary>
/// An object defined by its identity rather than its attributes.
/// Two entities are equal when they have the same type and the same <see cref="Id"/>.
/// </summary>
public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : notnull
{
    /// <summary>Creates the entity with the given identifier.</summary>
    /// <param name="id">The identifier of the entity.</param>
    protected Entity(TId id)
    {
        Id = id;
    }

    /// <summary>The identifier that makes this entity unique.</summary>
    public TId Id { get; protected init; }

    /// <inheritdoc />
    public bool Equals(Entity<TId>? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return GetType() == other.GetType() && EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is Entity<TId> other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(GetType(), Id);

    /// <summary>Returns whether both entities have the same type and identifier.</summary>
    public static bool operator ==(Entity<TId>? left, Entity<TId>? right) => Equals(left, right);

    /// <summary>Returns whether the entities differ in type or identifier.</summary>
    public static bool operator !=(Entity<TId>? left, Entity<TId>? right) => !Equals(left, right);
}
