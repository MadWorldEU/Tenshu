namespace MadWorldEU.Tenshu.Emails;

/// <summary>The outcome of a <see cref="DeleteEmailRegistrationCommand"/>.</summary>
public record DeleteEmailRegistrationResult
{
    /// <summary><c>true</c> when the registration was deleted; <c>false</c> when the owner has no registration with this identifier.</summary>
    public required bool Deleted { get; init; }
}
