using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Taskflow.Data;
using Taskflow.Models;

namespace Taskflow_Web.Controllers;

[Authorize]
public class PrioritiesController : Controller
{
    private readonly AppDbContext _db;

    public PrioritiesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var list = await _db.Priorities.OrderBy(p => p.Level).ToListAsync();
        return View(list);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(nameof(Priority.Name), nameof(Priority.Level))] Priority priority)
    {
        if (!ModelState.IsValid) return View(priority);
        _db.Priorities.Add(priority);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var p = await _db.Priorities.FindAsync(id);
        return p == null ? NotFound() : View(p);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind(nameof(Priority.Id), nameof(Priority.Name), nameof(Priority.Level))] Priority priority)
    {
        if (id != priority.Id) return BadRequest();
        if (!ModelState.IsValid) return View(priority);
        var existing = await _db.Priorities.FindAsync(id);
        if (existing == null) return NotFound();
        existing.Name = priority.Name;
        existing.Level = priority.Level;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Priorities.FindAsync(id);
        return p == null ? NotFound() : View(p);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var p = await _db.Priorities.FindAsync(id);
        if (p != null)
        {
            _db.Priorities.Remove(p);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
