namespace MadWorldEU.Tenshu.Emails;

/// <summary>The body of <c>POST /email-registrations</c>.</summary>
public record AddEmailRegistrationRequest
{
    /// <summary>The name of the company, at most 200 characters.</summary>
    public required string Company { get; init; }

    /// <summary>The email address used at the company, at most 254 characters. Must be unique for the owner.</summary>
    public required string Email { get; init; }

    /// <summary>The absolute http or https URL of the company's website, at most 2048 characters.</summary>
    public required string Website { get; init; }
}
