using Mediator;

namespace MadWorldEU.Tenshu.Emails;

/// <summary>Permanently deletes an email registration of an owner. This cannot be undone.</summary>
/// <param name="Id">The identifier of the registration to delete.</param>
/// <param name="OwnerId">The user who owns the registration; another owner's registration is never deleted.</param>
public sealed record DeleteEmailRegistrationCommand(Guid Id, Guid OwnerId) : IRequest<DeleteEmailRegistrationResult>;
