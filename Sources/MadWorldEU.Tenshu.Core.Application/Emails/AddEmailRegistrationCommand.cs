using Mediator;

namespace MadWorldEU.Tenshu.Emails;

/// <summary>Registers that an owner used an email address at a company.</summary>
/// <param name="OwnerId">The user who owns the registration.</param>
/// <param name="Company">The name of the company.</param>
/// <param name="Email">The email address used at the company. Must be unique for the owner.</param>
/// <param name="Website">The absolute http or https URL of the company's website.</param>
public sealed record AddEmailRegistrationCommand(
    Guid OwnerId,
    string Company,
    string Email,
    string Website) : IRequest<AddEmailRegistrationResult>;
