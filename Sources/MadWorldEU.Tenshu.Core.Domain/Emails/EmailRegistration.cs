using JetBrains.Annotations;
using MadWorldEU.Tenshu.Common;
using MadWorldEU.Tenshu.DomainDrivenDevelopment;

namespace MadWorldEU.Tenshu.Emails;

/// <summary>Records that an owner used an email address at a company.</summary>
public sealed class EmailRegistration : AggregateRoot<Guid>
{
    /// <summary>The company where the email address is used.</summary>
    public CompanyName Company { get; private set; }

    /// <summary>The email address that is used. Unique per owner.</summary>
    public EmailAddress Email { get; private set; }

    /// <summary>The website of the company.</summary>
    public WebsiteUrl Website { get; private set; }

    /// <summary>The user who owns this registration.</summary>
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

    /// <summary>Creates a new email registration with a new identifier.</summary>
    /// <param name="company">The company where the email address is used.</param>
    /// <param name="email">The email address that is used.</param>
    /// <param name="website">The website of the company.</param>
    /// <param name="owner">The user who owns the registration.</param>
    /// <returns>The new registration.</returns>
    public static EmailRegistration Create(CompanyName company, EmailAddress email, WebsiteUrl website, UserId owner)
    {
        ArgumentNullException.ThrowIfNull(company);
        ArgumentNullException.ThrowIfNull(email);
        ArgumentNullException.ThrowIfNull(website);
        ArgumentNullException.ThrowIfNull(owner);

        return new EmailRegistration(Guid.NewGuid(), company, email, website, owner);
    }
}