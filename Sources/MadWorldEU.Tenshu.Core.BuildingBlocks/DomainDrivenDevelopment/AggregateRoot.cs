namespace MadWorldEU.Tenshu.DomainDrivenDevelopment;

/// <summary>
/// The entry point of an aggregate: the only entity outside code may hold a reference to.
/// It guards the aggregate's invariants and collects the domain events raised inside it.
/// </summary>
public abstract class AggregateRoot<TId> : Entity<TId>, IAggregateRoot
    where TId : notnull
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>Creates the aggregate root with the given identifier.</summary>
    /// <param name="id">The identifier of the aggregate.</param>
    protected AggregateRoot(TId id) : base(id)
    {
    }

    /// <inheritdoc />
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>Records a domain event, to be dispatched after the aggregate is saved.</summary>
    /// <param name="domainEvent">The event that happened.</param>
    protected void RaiseDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    /// <inheritdoc />
    public void ClearDomainEvents() => _domainEvents.Clear();
}
