using JetBrains.Annotations;
using MadWorldEU.Tenshu.Common;
using MadWorldEU.Tenshu.DomainDrivenDevelopment;

namespace MadWorldEU.Tenshu.Emails;

public sealed class EmailRegistration : AggregateRoot<Guid>
{
    public CompanyName Company { get; private set; }
    public EmailAddress Email { get; private set; }
    public WebsiteUrl Website { get; private set; }
    public UserId Owner { get; private set; }

    // Only for EF Core: it sets Id and the properties after creating the object.
    [UsedImplicitly]
    private EmailRegistration() : base(Guid.Empty)
    {
        Company = null!;
        Email = null!;
        Website = null!;
        Owner = null!;
    }
    
    private EmailRegistration(Guid id, CompanyName company, EmailAddress email, WebsiteUrl website, UserId owner) : base(id)
    {
        Company = company;
        Email = email;
        Website = website;
        Owner = owner;
    }

    public static EmailRegistration Create(CompanyName company, EmailAddress email, WebsiteUrl website, UserId owner)
    {
        ArgumentNullException.ThrowIfNull(company);
        ArgumentNullException.ThrowIfNull(email);
        ArgumentNullException.ThrowIfNull(website);
        ArgumentNullException.ThrowIfNull(owner);

        return new EmailRegistration(Guid.NewGuid(), company, email, website, owner);
    }
}