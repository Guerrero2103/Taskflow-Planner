using System.ComponentModel.DataAnnotations;

namespace Taskflow_Web.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "E-mail is verplicht.")]
    [EmailAddress(ErrorMessage = "Geen geldig e-mailadres.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Weergavenaam is verplicht.")]
    [StringLength(200, MinimumLength = 2)]
    [Display(Name = "Weergavenaam")]
    public string DisplayName { get; set; } = null!;

    [Required(ErrorMessage = "Wachtwoord is verplicht.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Minimaal 8 tekens.")]
    [DataType(DataType.Password)]
    [Display(Name = "Wachtwoord")]
    public string Password { get; set; } = null!;

    [DataType(DataType.Password)]
    [Display(Name = "Wachtwoord bevestigen")]
    [Compare(nameof(Password), ErrorMessage = "Wachtwoorden komen niet overeen.")]
    public string ConfirmPassword { get; set; } = null!;

    [Display(Name = "Voorkeurstaal")]
    public string? PreferredLanguage { get; set; }
}

public class LoginViewModel
{
    [Required]
    [EmailAddress]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = null!;

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Wachtwoord")]
    public string Password { get; set; } = null!;

    [Display(Name = "Aangemeld blijven")]
    public bool RememberMe { get; set; }
}
