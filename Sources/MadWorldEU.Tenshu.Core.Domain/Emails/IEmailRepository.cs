using MadWorldEU.Tenshu.Common;

namespace MadWorldEU.Tenshu.Emails;

public interface IEmailRepository
{
    Task<IReadOnlyList<EmailRegistration>> GetEmailRegistrationsByOwner(UserId owner, CancellationToken cancellationToken = default);
    Task<bool> EmailExists(UserId owner, EmailAddress email, CancellationToken cancellationToken = default);
    Task Add(EmailRegistration registration, CancellationToken cancellationToken = default);
}