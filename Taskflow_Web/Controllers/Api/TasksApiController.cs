using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Taskflow.Data;
using Taskflow.Models;

namespace Taskflow_Web.Controllers.Api;

/// <summary>REST API voor taken (o.a. consumptie door mobiele app). Zelfde cookie-authenticatie als MVC na login.</summary>
[Authorize]
[ApiController]
[Route("api/tasks")]
public class TasksApiController : ControllerBase
{
    private readonly AppDbContext _db;

    public TasksApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItem>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Tasks
            .AsNoTracking()
            .Include(t => t.Category)
            .Include(t => t.Priority)
            .Include(t => t.Assignee)
            .OrderBy(t => t.DueDate)
            .ToListAsync(ct);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskItem>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.Tasks
            .AsNoTracking()
            .Include(t => t.Category)
            .Include(t => t.Priority)
            .Include(t => t.Assignee)
            .FirstOrDefaultAsync(t => t.Id == id, ct);
        return item == null ? NotFound() : Ok(item);
    }

    /// <summary>Aantal open taken (Todo of Doing) — gebruikt op homepagina via Ajax.</summary>
    [HttpGet("open-count")]
    public async Task<ActionResult<int>> GetOpenCount(CancellationToken ct)
    {
        var count = await _db.Tasks.CountAsync(
            t => t.Status == Taskflow.Models.TaskStatus.Todo || t.Status == Taskflow.Models.TaskStatus.Doing,
            ct);
        return Ok(count);
    }

    [HttpPost]
    public async Task<ActionResult<TaskItem>> Create([FromBody] TaskItem task, CancellationToken ct)
    {
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TaskItem input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest();
        var existing = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (existing == null) return NotFound();
        existing.Title = input.Title;
        existing.Description = input.Description;
        existing.Status = input.Status;
        existing.DueDate = input.DueDate;
        existing.CategoryId = input.CategoryId;
        existing.PriorityId = input.PriorityId;
        existing.AssigneeId = input.AssigneeId;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var existing = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (existing == null) return NotFound();
        _db.Tasks.Remove(existing);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
