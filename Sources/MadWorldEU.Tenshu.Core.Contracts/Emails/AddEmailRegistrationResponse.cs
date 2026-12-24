namespace MadWorldEU.Tenshu.Emails;

/// <summary>The response of <c>POST /email-registrations</c>.</summary>
public record AddEmailRegistrationResponse
{
    /// <summary>The identifier of the new email registration.</summary>
    public required Guid Id { get; init; }
}
