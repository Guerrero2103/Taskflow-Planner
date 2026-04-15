using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Taskflow.Data;
using Taskflow.Models;

namespace Taskflow_Web.Controllers;

/// <summary>CRUD voor gebruikersprofielen (koppeling naar Identity optioneel via IdentityUserId).</summary>
[Authorize]
public class ProfilesController : Controller
{
    private readonly AppDbContext _db;

    public ProfilesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var list = await _db.UserProfiles.OrderBy(p => p.DisplayName).ToListAsync();
        return View(list);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(nameof(UserProfile.DisplayName), nameof(UserProfile.Email))] UserProfile profile)
    {
        if (!ModelState.IsValid) return View(profile);
        _db.UserProfiles.Add(profile);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var p = await _db.UserProfiles.FindAsync(id);
        return p == null ? NotFound() : View(p);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind(nameof(UserProfile.Id), nameof(UserProfile.DisplayName), nameof(UserProfile.Email))] UserProfile profile)
    {
        if (id != profile.Id) return BadRequest();
        if (!ModelState.IsValid) return View(profile);
        var existing = await _db.UserProfiles.FindAsync(id);
        if (existing == null) return NotFound();
        existing.DisplayName = profile.DisplayName;
        existing.Email = profile.Email;
        // IdentityUserId is managed separately; do not overwrite here.
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.UserProfiles.FindAsync(id);
        return p == null ? NotFound() : View(p);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var p = await _db.UserProfiles.FindAsync(id);
        if (p != null)
        {
            _db.UserProfiles.Remove(p);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
