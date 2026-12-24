namespace MadWorldEU.Tenshu.DomainDrivenDevelopment;

/// <summary>
/// Convenience base for domain events. Declare events as records:
/// <c>public sealed record EmailRegistered(EmailId EmailId) : DomainEvent;</c>
/// </summary>
public abstract record DomainEvent : IDomainEvent
{
    /// <inheritdoc />
    public DateTimeOffset OccurredOn { get; init; } = DateTimeOffset.UtcNow;
}
