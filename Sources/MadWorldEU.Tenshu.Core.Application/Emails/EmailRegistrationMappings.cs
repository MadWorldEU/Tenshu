namespace MadWorldEU.Tenshu.Emails;

/// <summary>Maps email registration entities to application results.</summary>
internal static class EmailRegistrationMappings
{
    extension(IReadOnlyList<EmailRegistration> registrations)
    {
        /// <summary>Maps the email registrations to a <see cref="GetEmailRegistrationsByOwnerResult"/>, sorted by company.</summary>
        internal GetEmailRegistrationsByOwnerResult ToResult() => new()
        {
            EmailRegistrations = [.. registrations
                .OrderBy(registration => registration.Company.Value, StringComparer.OrdinalIgnoreCase)
                .Select(registration => registration.ToResult())],
        };
    }

    extension(EmailRegistration registration)
    {
        private EmailRegistrationResult ToResult() => new()
        {
            Id = registration.Id,
            Company = registration.Company.Value,
            Email = registration.Email.Value,
            Website = registration.Website.Value,
        };
    }
}
