namespace MadWorldEU.Tenshu.Emails;

/// <summary>The outcome of an <see cref="AddEmailRegistrationCommand"/>.</summary>
public record AddEmailRegistrationResult
{
    /// <summary>The identifier of the new email registration.</summary>
    public required Guid Id { get; init; }
}
