using MadWorldEU.Tenshu.Common;
using Mediator;

namespace MadWorldEU.Tenshu.Emails;

/// <summary>Loads the email registrations of an owner, sorted by company.</summary>
public sealed class GetEmailRegistrationsByOwnerQueryHandler(IEmailRepository repository)
    : IRequestHandler<GetEmailRegistrationsByOwnerQuery, GetEmailRegistrationsByOwnerResult>
{
    /// <inheritdoc />
    public async ValueTask<GetEmailRegistrationsByOwnerResult> Handle(GetEmailRegistrationsByOwnerQuery request, CancellationToken cancellationToken)
    {
        var owner = UserId.Create(request.OwnerId);
        var registrations = await repository.GetEmailRegistrationsByOwner(owner, cancellationToken);
        return registrations.ToResult();
    }
}
