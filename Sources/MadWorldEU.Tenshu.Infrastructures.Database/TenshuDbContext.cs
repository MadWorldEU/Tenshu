using MadWorldEU.Tenshu.Emails;
using Microsoft.EntityFrameworkCore;

namespace MadWorldEU.Tenshu;

public sealed class TenshuDbContext(DbContextOptions<TenshuDbContext> options) : DbContext(options)
{
    public DbSet<EmailRegistration> EmailRegistrations => Set<EmailRegistration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new EmailConfiguration());
    }
}