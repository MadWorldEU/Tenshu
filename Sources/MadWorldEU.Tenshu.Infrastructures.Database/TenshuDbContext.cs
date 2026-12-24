using MadWorldEU.Tenshu.Emails;
using Microsoft.EntityFrameworkCore;

namespace MadWorldEU.Tenshu;

/// <summary>The Entity Framework Core database context of Tenshu.</summary>
public sealed class TenshuDbContext(DbContextOptions<TenshuDbContext> options) : DbContext(options)
{
    /// <summary>All email registrations, stored in the <c>email_registrations</c> table.</summary>
    public DbSet<EmailRegistration> EmailRegistrations => Set<EmailRegistration>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new EmailConfiguration());
    }
}