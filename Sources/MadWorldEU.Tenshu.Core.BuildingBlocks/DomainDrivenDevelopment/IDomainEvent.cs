namespace MadWorldEU.Tenshu.DomainDrivenDevelopment;

/// <summary>
/// Something that happened in the domain that other parts of the system may react to.
/// Name implementations in the past tense, e.g. <c>EmailRegistered</c>.
/// </summary>
public interface IDomainEvent
{
    DateTimeOffset OccurredOn { get; }
}
