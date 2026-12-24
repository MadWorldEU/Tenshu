using Mediator;

namespace MadWorldEU.Tenshu.Emails;

/// <summary>Gets all email registrations of one owner.</summary>
/// <param name="OwnerId">The user whose registrations are returned.</param>
public sealed record GetEmailRegistrationsByOwnerQuery(Guid OwnerId) : IRequest<GetEmailRegistrationsByOwnerResult>;
