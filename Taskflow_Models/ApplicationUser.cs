using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Taskflow.Models;

/// <summary>
/// Uitbreiding op IdentityUser met extra profielvelden (opdracht: eigen Identity-gebruikersklasse).
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>Weergavenaam naast UserName/Email.</summary>
    [Required(ErrorMessage = "DisplayName is verplicht.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "DisplayName moet tussen 2 en 200 tekens zijn.")]
    [PersonalData]
    public string DisplayName { get; set; } = null!;

    /// <summary>Voorkeurstaal (bv. nl, fr, en) voor UI-localisatie.</summary>
    [StringLength(10)]
    [PersonalData]
    public string? PreferredLanguage { get; set; }
}
