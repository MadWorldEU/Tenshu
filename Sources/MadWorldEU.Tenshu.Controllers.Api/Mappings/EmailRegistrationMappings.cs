using MadWorldEU.Tenshu.Emails;

namespace MadWorldEU.Tenshu.Mappings;

/// <summary>Maps between the API contracts and the application commands, queries and results.</summary>
internal static class EmailRegistrationMappings
{
    extension(AddEmailRegistrationRequest request)
    {
        /// <summary>Maps the request to an <see cref="AddEmailRegistrationCommand"/> for the given owner.</summary>
        /// <param name="ownerId">The user who owns the new registration.</param>
        internal AddEmailRegistrationCommand ToCommand(Guid ownerId) => new(
            ownerId,
            request.Company,
            request.Email,
            request.Website);
    }

    extension(AddEmailRegistrationResult result)
    {
        /// <summary>Maps the result to an <see cref="AddEmailRegistrationResponse"/>.</summary>
        internal AddEmailRegistrationResponse ToResponse() => new()
        {
            Id = result.Id,
        };
    }

    extension(GetEmailRegistrationsByOwnerResult result)
    {
        /// <summary>Maps the result and every registration it contains to a <see cref="GetEmailRegistrationsByOwnerResponse"/>.</summary>
        internal GetEmailRegistrationsByOwnerResponse ToResponse() => new()
        {
            EmailRegistrations = [.. result.EmailRegistrations.Select(registration => registration.ToResponse())],
        };
    }

    extension(EmailRegistrationResult result)
    {
        private EmailRegistrationResponse ToResponse() => new()
        {
            Id = result.Id,
            Company = result.Company,
            Email = result.Email,
            Website = result.Website,
        };
    }
}
