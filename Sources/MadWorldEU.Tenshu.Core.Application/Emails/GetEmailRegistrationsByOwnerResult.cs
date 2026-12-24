namespace MadWorldEU.Tenshu.Emails;

/// <summary>The outcome of a <see cref="GetEmailRegistrationsByOwnerQuery"/>.</summary>
public record GetEmailRegistrationsByOwnerResult
{
    /// <summary>The owner's registrations, sorted by company name.</summary>
    public required IReadOnlyList<EmailRegistrationResult> EmailRegistrations { get; init; }
}

/// <summary>One email registration, with its values as plain text.</summary>
public record EmailRegistrationResult
{
    /// <summary>The identifier of the registration.</summary>
    public required Guid Id { get; init; }

    /// <summary>The company where the email address is used.</summary>
    public required string Company { get; init; }

    /// <summary>The email address, in lowercase.</summary>
    public required string Email { get; init; }

    /// <summary>The website of the company.</summary>
    public required string Website { get; init; }
}
