using System.Net;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Taskflow.Models;
using Taskflow_Web.Models;
using Taskflow_Web.Services;

namespace Taskflow_Web.Controllers;

/// <summary>
/// Aangepaste registratie en login met extra profielvelden (DisplayName, voorkeurstaal) en e-mailbevestiging.
/// </summary>
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ITaskflowEmailSender _emailSender;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ITaskflowEmailSender emailSender,
        ILogger<AccountController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _emailSender = emailSender;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            DisplayName = model.DisplayName,
            PreferredLanguage = string.IsNullOrWhiteSpace(model.PreferredLanguage) ? "nl" : model.PreferredLanguage,
            EmailConfirmed = false
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        await _userManager.AddToRoleAsync(user, TaskflowRoles.Geregistreerd);

        var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var codeBytes = Encoding.UTF8.GetBytes(code);
        var codeEncoded = WebEncoders.Base64UrlEncode(codeBytes);
        var callbackUrl = Url.Action(
            nameof(ConfirmEmail),
            "Account",
            new { userId = user.Id, code = codeEncoded },
            Request.Scheme)!;

        try
        {
            var safeUrl = WebUtility.HtmlEncode(callbackUrl);
            await _emailSender.SendEmailAsync(
                model.Email,
                "Bevestig je account — TaskFlow",
                $"<p>Klik <a href=\"{safeUrl}\">hier</a> om je e-mail te bevestigen.</p>");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bevestigingsmail verzenden mislukt");
            ModelState.AddModelError(string.Empty,
                "Account aangemaakt, maar de bevestigingsmail kon niet worden verzonden. Neem contact op of configureer SMTP (User Secrets).");
            return View(model);
        }

        TempData["Message"] = "Controleer je inbox en bevestig je e-mailadres voordat je inlogt.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmEmail(string userId, string code)
    {
        if (userId == null || code == null)
            return RedirectToAction(nameof(HomeController.Index), "Home");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            TempData["Error"] = "Onbekende gebruiker.";
            return RedirectToAction(nameof(Login));
        }

        try
        {
            var decoded = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            var result = await _userManager.ConfirmEmailAsync(user, decoded);
            if (result.Succeeded)
            {
                TempData["Message"] = "E-mail bevestigd. Je kunt nu inloggen.";
                return RedirectToAction(nameof(Login));
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Ongeldige bevestigingscode");
        }

        TempData["Error"] = "Bevestigen mislukt of link verlopen.";
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Ongeldige login.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(user.UserName!, model.Password, model.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        if (result.IsLockedOut)
            ModelState.AddModelError(string.Empty, "Account tijdelijk geblokkeerd. Probeer later opnieuw of neem contact op.");
        else
            ModelState.AddModelError(string.Empty, "Ongeldige login.");

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(HomeController.Index), "Home");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied() => View();
}
