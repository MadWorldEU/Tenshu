using MadWorldEU.Tenshu.Common;
using MadWorldEU.Tenshu.DomainDrivenDevelopment;
using Mediator;

namespace MadWorldEU.Tenshu.Emails;

/// <summary>Validates and saves a new email registration.</summary>
/// <remarks>Throws a <see cref="DomainException"/> when a value is invalid or the owner already registered the email address.</remarks>
public sealed class AddEmailRegistrationCommandHandler(IEmailRepository repository)
    : IRequestHandler<AddEmailRegistrationCommand, AddEmailRegistrationResult>
{
    /// <inheritdoc />
    public async ValueTask<AddEmailRegistrationResult> Handle(AddEmailRegistrationCommand request, CancellationToken cancellationToken)
    {
        // Each Create validates its own value and throws a DomainException when it is invalid.
        var owner = UserId.Create(request.OwnerId);
        var company = CompanyName.Create(request.Company);
        var email = EmailAddress.Create(request.Email);
        var website = WebsiteUrl.Create(request.Website);

        // Checked here for a clear error; the unique (owner, email) index still catches two requests at the same moment.
        if (await repository.EmailExists(owner, email, cancellationToken))
        {
            throw new DomainException("This email address is already registered.");
        }

        var registration = EmailRegistration.Create(company, email, website, owner);
        await repository.Add(registration, cancellationToken);

        return new AddEmailRegistrationResult { Id = registration.Id };
    }
}
