using MadWorldEU.Tenshu.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MadWorldEU.Tenshu.Emails;

/// <summary>Maps <see cref="EmailRegistration"/> to its table: one column per value object and a unique index on owner and email.</summary>
public sealed class EmailConfiguration : IEntityTypeConfiguration<EmailRegistration>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<EmailRegistration> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id)
            .ValueGeneratedNever();

        builder.Property(r => r.Email)
            .HasConversion<EmailAddressConverter>()
            .HasMaxLength(EmailAddress.MaxLength)
            .IsRequired();

        builder.Property(r => r.Company)
            .HasConversion<CompanyNameConverter>()
            .HasMaxLength(CompanyName.MaxLength)
            .IsRequired();

        builder.Property(r => r.Website)
            .HasConversion<WebsiteUrlConverter>()
            .HasMaxLength(WebsiteUrl.MaxLength)
            .IsRequired();

        builder.Property(r => r.Owner)
            .HasConversion<UserIdConverter>()
            .IsRequired();
        
        builder.HasIndex(r => new { r.Owner, r.Email })
            .IsUnique();
        
        builder.Ignore(r => r.DomainEvents);
    }
}