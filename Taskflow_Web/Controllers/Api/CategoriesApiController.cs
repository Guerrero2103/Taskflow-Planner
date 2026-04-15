using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Taskflow.Data;
using Taskflow.Models;

namespace Taskflow_Web.Controllers.Api;

[Authorize]
[ApiController]
[Route("api/categories")]
public class CategoriesApiController : ControllerBase
{
    private readonly AppDbContext _db;

    public CategoriesApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Category>>> GetAll(CancellationToken ct) =>
        Ok(await _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Category>> Get(int id, CancellationToken ct)
    {
        var c = await _db.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        return c == null ? NotFound() : Ok(c);
    }

    [HttpPost]
    public async Task<ActionResult<Category>> Post([FromBody] Category c, CancellationToken ct)
    {
        _db.Categories.Add(c);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Get), new { id = c.Id }, c);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] Category c, CancellationToken ct)
    {
        if (id != c.Id) return BadRequest();
        var e = await _db.Categories.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e == null) return NotFound();
        e.Name = c.Name;
        e.Description = c.Description;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var e = await _db.Categories.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e == null) return NotFound();
        _db.Categories.Remove(e);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
