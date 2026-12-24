namespace MadWorldEU.Tenshu.DomainDrivenDevelopment;

/// <summary>
/// Something that happened in the domain that other parts of the system may react to.
/// Name implementations in the past tense, e.g. <c>EmailRegistered</c>.
/// </summary>
public interface IDomainEvent
{
    /// <summary>When the event happened, in UTC.</summary>
    DateTimeOffset OccurredOn { get; }
}
