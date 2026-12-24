using MadWorldEU.Tenshu.Common;
using Microsoft.EntityFrameworkCore;

namespace MadWorldEU.Tenshu.Emails;

public sealed class EmailRepository(TenshuDbContext dbContext) : IEmailRepository
{
    public async Task<IReadOnlyList<EmailRegistration>> GetEmailRegistrationsByOwner(UserId owner, CancellationToken cancellationToken = default)
    {
        return await dbContext.EmailRegistrations
            .AsNoTracking()
            .Where(r => r.Owner == owner)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> EmailExists(UserId owner, EmailAddress email, CancellationToken cancellationToken = default)
    {
        return dbContext.EmailRegistrations
            .AnyAsync(r => r.Owner == owner && r.Email == email, cancellationToken);
    }

    public async Task Add(EmailRegistration registration, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(registration);

        dbContext.EmailRegistrations.Add(registration);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
