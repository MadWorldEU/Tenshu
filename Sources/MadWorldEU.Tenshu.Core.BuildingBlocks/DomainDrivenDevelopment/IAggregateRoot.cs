namespace MadWorldEU.Tenshu.DomainDrivenDevelopment;

/// <summary>
/// Non-generic marker for aggregate roots, so infrastructure (e.g. a DbContext dispatching
/// domain events) can find them without knowing the identifier type.
/// </summary>
public interface IAggregateRoot
{
    /// <summary>The domain events raised since the aggregate was loaded or last cleared.</summary>
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

    /// <summary>Removes all recorded domain events, usually after they were dispatched.</summary>
    void ClearDomainEvents();
}
