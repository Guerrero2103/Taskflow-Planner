using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Taskflow.Data;
using Taskflow.Models;

namespace Taskflow_Web.Controllers;

/// <summary>Dagoverzicht: taken met vervaldatum op gekozen dag (standaard vandaag).</summary>
[Authorize]
public class PlannerController : Controller
{
    private readonly AppDbContext _db;

    public PlannerController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Day(DateTime? date)
    {
        var day = (date ?? DateTime.Today).Date;
        var next = day.AddDays(1);

        var baseQ = _db.Tasks
            .Include(x => x.Category)
            .Include(x => x.Priority)
            .Include(x => x.Assignee)
            .AsQueryable();

        var list = await (
            from t in baseQ
            where t.DueDate >= day && t.DueDate < next
            orderby t.DueDate
            select t).ToListAsync();

        ViewBag.Day = day;
        return View(list);
    }
}
