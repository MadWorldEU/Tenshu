using MadWorldEU.Tenshu.Common;
using Microsoft.EntityFrameworkCore;

namespace MadWorldEU.Tenshu.Emails;

/// <summary>The Entity Framework Core implementation of <see cref="IEmailRepository"/>.</summary>
public sealed class EmailRepository(TenshuDbContext dbContext) : IEmailRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<EmailRegistration>> GetEmailRegistrationsByOwner(UserId owner, CancellationToken cancellationToken = default)
    {
        return await dbContext.EmailRegistrations
            .AsNoTracking()
            .Where(r => r.Owner == owner)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> EmailExists(UserId owner, EmailAddress email, CancellationToken cancellationToken = default)
    {
        return dbContext.EmailRegistrations
            .AnyAsync(r => r.Owner == owner && r.Email == email, cancellationToken);
    }

    /// <inheritdoc />
    public async Task Add(EmailRegistration registration, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(registration);

        dbContext.EmailRegistrations.Add(registration);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> Delete(Guid id, UserId owner, CancellationToken cancellationToken = default)
    {
        // A single DELETE statement in the database, without loading the registration first.
        var deleted = await dbContext.EmailRegistrations
            .Where(r => r.Id == id && r.Owner == owner)
            .ExecuteDeleteAsync(cancellationToken);

        return deleted > 0;
    }
}
