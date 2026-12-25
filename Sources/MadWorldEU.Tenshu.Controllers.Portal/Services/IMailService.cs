using MadWorldEU.Tenshu.Emails;

namespace MadWorldEU.Tenshu.Services;

public interface IMailService
{
    /// <summary>Gets all email registrations of the current owner, sorted by company (<c>GET /email-registrations</c>).</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    Task<GetEmailRegistrationsByOwnerResponse> GetEmailRegistrations(CancellationToken cancellationToken = default);

    /// <summary>Adds an email registration for the current owner (<c>POST /email-registrations</c>).</summary>
    /// <param name="request">The company, email address and website to register.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The identifier of the new registration.</returns>
    Task<AddEmailRegistrationResponse> AddEmailRegistration(AddEmailRegistrationRequest request, CancellationToken cancellationToken = default);
}