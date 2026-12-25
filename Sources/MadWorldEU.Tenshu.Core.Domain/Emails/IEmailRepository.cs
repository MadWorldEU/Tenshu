using MadWorldEU.Tenshu.Common;

namespace MadWorldEU.Tenshu.Emails;

/// <summary>Stores and retrieves <see cref="EmailRegistration"/> aggregates.</summary>
public interface IEmailRepository
{
    /// <summary>Gets all email registrations of an owner.</summary>
    /// <param name="owner">The owner of the registrations.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The registrations, or an empty list when the owner has none.</returns>
    Task<IReadOnlyList<EmailRegistration>> GetEmailRegistrationsByOwner(UserId owner, CancellationToken cancellationToken = default);

    /// <summary>Checks whether an owner already registered an email address.</summary>
    /// <param name="owner">The owner of the registrations.</param>
    /// <param name="email">The email address to look for.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns><c>true</c> when the owner already has a registration with this email address.</returns>
    Task<bool> EmailExists(UserId owner, EmailAddress email, CancellationToken cancellationToken = default);

    /// <summary>Adds a new email registration and saves it right away.</summary>
    /// <param name="registration">The registration to add.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    Task Add(EmailRegistration registration, CancellationToken cancellationToken = default);

    /// <summary>Permanently deletes an email registration of an owner. This cannot be undone.</summary>
    /// <param name="id">The identifier of the registration.</param>
    /// <param name="owner">The owner of the registration; another owner's registration is never deleted.</param>
    /// <param name="cancellationToken">Cancels the delete.</param>
    /// <returns><c>true</c> when the registration was deleted; <c>false</c> when the owner has no registration with this identifier.</returns>
    Task<bool> Delete(Guid id, UserId owner, CancellationToken cancellationToken = default);
}