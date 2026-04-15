using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Taskflow.Data;
using Taskflow.Models;

namespace Taskflow_Web.Controllers;

/// <summary>
/// Elementair gebruikersbeheer: rollen toekennen, account blokkeren/deblokkeren (alleen Administrator).
/// </summary>
[Authorize(Roles = TaskflowRoles.Administrator)]
public class AdminController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _db;
    private readonly ILogger<AdminController> _logger;

    public AdminController(UserManager<ApplicationUser> userManager, AppDbContext db, ILogger<AdminController> logger)
    {
        _userManager = userManager;
        _db = db;
        _logger = logger;
    }

    public async Task<IActionResult> Users()
    {
        var users = await _db.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync();
        var vm = new List<AdminUserRow>();
        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            vm.Add(new AdminUserRow
            {
                Id = u.Id,
                Email = u.Email ?? "",
                DisplayName = u.DisplayName,
                Roles = string.Join(", ", roles),
                LockoutEnd = u.LockoutEnd,
                LockoutEnabled = u.LockoutEnabled
            });
        }
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetRole(string userId, string roleName)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        if (!await _userManager.IsInRoleAsync(user, roleName))
        {
            var r = await _userManager.AddToRoleAsync(user, roleName);
            if (!r.Succeeded)
            {
                TempData["Error"] = string.Join(" ", r.Errors.Select(e => e.Description));
                return RedirectToAction(nameof(Users));
            }
            _logger.LogInformation("Rol {Role} toegekend aan {Email}", roleName, user.Email);
        }

        TempData["Message"] = "Rol bijgewerkt.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveRole(string userId, string roleName)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        await _userManager.RemoveFromRoleAsync(user, roleName);
        _logger.LogInformation("Rol {Role} verwijderd van {Email}", roleName, user.Email);
        TempData["Message"] = "Rol verwijderd.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BlockUser(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        await _userManager.SetLockoutEnabledAsync(user, true);
        await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
        _logger.LogWarning("Gebruiker geblokkeerd: {Email}", user.Email);
        TempData["Message"] = "Gebruiker geblokkeerd.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UnblockUser(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        await _userManager.SetLockoutEndDateAsync(user, null);
        await _userManager.SetLockoutEnabledAsync(user, false);
        _logger.LogInformation("Gebruiker gedeblokkeerd: {Email}", user.Email);
        TempData["Message"] = "Gebruiker gedeblokkeerd.";
        return RedirectToAction(nameof(Users));
    }
}

public class AdminUserRow
{
    public string Id { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public string Roles { get; set; } = null!;
    public DateTimeOffset? LockoutEnd { get; set; }
    public bool LockoutEnabled { get; set; }
}
