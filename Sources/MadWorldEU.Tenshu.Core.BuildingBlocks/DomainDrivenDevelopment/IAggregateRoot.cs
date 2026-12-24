namespace MadWorldEU.Tenshu.DomainDrivenDevelopment;

/// <summary>
/// Non-generic marker for aggregate roots, so infrastructure (e.g. a DbContext dispatching
/// domain events) can find them without knowing the identifier type.
/// </summary>
public interface IAggregateRoot
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

    void ClearDomainEvents();
}
