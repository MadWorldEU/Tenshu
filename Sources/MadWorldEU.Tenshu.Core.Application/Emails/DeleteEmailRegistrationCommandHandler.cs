using MadWorldEU.Tenshu.Common;
using MadWorldEU.Tenshu.DomainDrivenDevelopment;
using Mediator;

namespace MadWorldEU.Tenshu.Emails;

/// <summary>Permanently deletes an email registration of an owner.</summary>
/// <remarks>
/// Throws a <see cref="DomainException"/> when the owner id is empty. A registration that does not exist,
/// or belongs to another owner, is not an error: the result then reports that nothing was deleted.
/// </remarks>
public sealed class DeleteEmailRegistrationCommandHandler(IEmailRepository repository)
    : IRequestHandler<DeleteEmailRegistrationCommand, DeleteEmailRegistrationResult>
{
    /// <inheritdoc />
    public async ValueTask<DeleteEmailRegistrationResult> Handle(DeleteEmailRegistrationCommand request, CancellationToken cancellationToken)
    {
        var owner = UserId.Create(request.OwnerId);
        var deleted = await repository.Delete(request.Id, owner, cancellationToken);

        return new DeleteEmailRegistrationResult { Deleted = deleted };
    }
}
