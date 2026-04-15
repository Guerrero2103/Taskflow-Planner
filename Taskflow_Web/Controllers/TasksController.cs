using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Taskflow.Data;
using Taskflow.Models;

namespace Taskflow_Web.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        private readonly AppDbContext _db;

        public TasksController(AppDbContext db)
        {
            _db = db;
        }

        /// <summary>Filter op status met LINQ query-syntax (rubric).</summary>
        private static IQueryable<TaskItem> FilterByStatus(IQueryable<TaskItem> source, Taskflow.Models.TaskStatus? status)
        {
            if (status == null) return source;
            return from t in source where t.Status == status.Value select t;
        }

        /// <summary>Lege select-waarden en '0' mogen geen FK zijn.</summary>
        private static void NormalizeOptionalForeignKeys(TaskItem task)
        {
            if (task.CategoryId is 0) task.CategoryId = null;
            if (task.PriorityId is 0) task.PriorityId = null;
            if (task.AssigneeId is 0) task.AssigneeId = null;
        }

        // GET: Taken lijst (filter + sortering; zelfde logica als TablePartial voor Ajax)
        public async Task<IActionResult> Index(Taskflow.Models.TaskStatus? status, string? sort)
        {
            var list = await BuildTaskListAsync(status, sort);
            ViewBag.CurrentStatus = status;
            ViewBag.Sort = sort ?? "due";
            return View(list);
        }

        /// <summary>Deeltabel voor Ajax-herladen op de index.</summary>
        [HttpGet]
        public async Task<IActionResult> TablePartial(Taskflow.Models.TaskStatus? status, string? sort)
        {
            var list = await BuildTaskListAsync(status, sort);
            return PartialView("_TaskTable", list);
        }

        private async Task<List<TaskItem>> BuildTaskListAsync(Taskflow.Models.TaskStatus? status, string? sort)
        {
            var q = _db.Tasks
                .Include(t => t.Category)
                .Include(t => t.Priority)
                .Include(t => t.Assignee)
                .AsQueryable();

            q = FilterByStatus(q, status);

            q = (sort?.ToLowerInvariant()) switch
            {
                "title" => q.OrderBy(t => t.Title),
                "status" => q.OrderBy(t => t.Status),
                _ => q.OrderBy(t => t.DueDate)
            };

            return await q.ToListAsync();
        }

        // GET: Nieuw taak formulier
        public async Task<IActionResult> Create()
        {
            // Laad categorieùn en prioriteiten voor dropdown
            ViewBag.Categories = await _db.Categories.ToListAsync();
            ViewBag.Priorities = await _db.Priorities.ToListAsync();
            ViewBag.Users = await _db.UserProfiles.ToListAsync();
            return View();
        }

        // POST: Sla nieuw taak op
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind(nameof(TaskItem.Title), nameof(TaskItem.Description), nameof(TaskItem.Status), nameof(TaskItem.DueDate), nameof(TaskItem.CategoryId), nameof(TaskItem.PriorityId), nameof(TaskItem.AssigneeId))] TaskItem task)
        {
            NormalizeOptionalForeignKeys(task);

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Tasks.Add(task);
                    await _db.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "Opslaan mislukt. Kies een bestaande categorie, prioriteit en/of gebruiker, of laat die velden leeg.");
                }
            }

            ViewBag.Categories = await _db.Categories.ToListAsync();
            ViewBag.Priorities = await _db.Priorities.ToListAsync();
            ViewBag.Users = await _db.UserProfiles.ToListAsync();
            return View(task);
        }

        // GET: Bewerk taak
        public async Task<IActionResult> Edit(int id)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task == null) return NotFound();

            ViewBag.Categories = await _db.Categories.ToListAsync();
            ViewBag.Priorities = await _db.Priorities.ToListAsync();
            ViewBag.Users = await _db.UserProfiles.ToListAsync();
            return View(task);
        }

        // POST: Update taak
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Status,DueDate,CategoryId,PriorityId,AssigneeId")] TaskItem task)
        {
            if (id != task.Id) return BadRequest();

            NormalizeOptionalForeignKeys(task);

            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _db.Tasks.FindAsync(id);
                    if (existing == null) return NotFound();

                    existing.Title = task.Title;
                    existing.Description = task.Description;
                    existing.Status = task.Status;
                    existing.CategoryId = task.CategoryId;
                    existing.PriorityId = task.PriorityId;
                    existing.DueDate = task.DueDate;
                    existing.AssigneeId = task.AssigneeId;

                    await _db.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _db.Tasks.AnyAsync(e => e.Id == task.Id))
                        return NotFound();
                    throw;
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, "Opslaan mislukt. Kies een bestaande categorie, prioriteit en/of gebruiker, of laat die velden leeg.");
                }
            }

            ViewBag.Categories = await _db.Categories.ToListAsync();
            ViewBag.Priorities = await _db.Priorities.ToListAsync();
            ViewBag.Users = await _db.UserProfiles.ToListAsync();
            return View(task);
        }

        // GET: Verwijder taak (bevestiging)
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _db.Tasks
                .Include(t => t.Category)
                .Include(t => t.Priority)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (task == null) return NotFound();

            return View(task);
        }

        // POST: Verwijder taak
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task != null)
            {
                _db.Tasks.Remove(task);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}