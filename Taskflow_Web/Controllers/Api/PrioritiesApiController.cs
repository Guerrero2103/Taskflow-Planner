using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Taskflow.Data;
using Taskflow.Models;

namespace Taskflow_Web.Controllers.Api;

[Authorize]
[ApiController]
[Route("api/priorities")]
public class PrioritiesApiController : ControllerBase
{
    private readonly AppDbContext _db;

    public PrioritiesApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Priority>>> GetAll(CancellationToken ct) =>
        Ok(await _db.Priorities.AsNoTracking().OrderBy(p => p.Level).ToListAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Priority>> Get(int id, CancellationToken ct)
    {
        var p = await _db.Priorities.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        return p == null ? NotFound() : Ok(p);
    }

    [HttpPost]
    public async Task<ActionResult<Priority>> Post([FromBody] Priority p, CancellationToken ct)
    {
        _db.Priorities.Add(p);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Get), new { id = p.Id }, p);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] Priority p, CancellationToken ct)
    {
        if (id != p.Id) return BadRequest();
        var e = await _db.Priorities.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e == null) return NotFound();
        e.Name = p.Name;
        e.Level = p.Level;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var e = await _db.Priorities.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e == null) return NotFound();
        _db.Priorities.Remove(e);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
