using System.ComponentModel.DataAnnotations;
using MadWorldEU.Tenshu.Emails;

namespace MadWorldEU.Tenshu.Pages.Emails;

/// <summary>
/// The values of the "Add registration" form. They are checked with the same rules and limits as the domain,
/// so most mistakes show up before anything is sent; the API still checks everything again.
/// </summary>
public sealed class EmailRegistrationForm
{
    /// <summary>The name of the company, at most 200 characters.</summary>
    [Required(ErrorMessage = "Enter the company name.")]
    [StringLength(200, ErrorMessage = "The company name can be at most 200 characters.")]
    public string Company { get; set; } = "";

    /// <summary>The email address used at the company, at most 254 characters.</summary>
    [Required(ErrorMessage = "Enter the email address.")]
    [StringLength(254, ErrorMessage = "The email address can be at most 254 characters.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address, like name@example.com.")]
    public string Email { get; set; } = "";

    /// <summary>The company's website, with or without <c>https://</c>.</summary>
    [Required(ErrorMessage = "Enter the website.")]
    [StringLength(2048, ErrorMessage = "The website can be at most 2048 characters.")]
    [WebsiteUrl]
    public string Website { get; set; } = "";

    /// <summary>Creates the request for the API, with trimmed values and a full website URL.</summary>
    public AddEmailRegistrationRequest ToRequest() => new()
    {
        Company = Company.Trim(),
        Email = Email.Trim(),
        Website = WebsiteUrlAttribute.Normalize(Website),
    };
}
