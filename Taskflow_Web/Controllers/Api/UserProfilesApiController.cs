using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Taskflow.Data;
using Taskflow.Models;

namespace Taskflow_Web.Controllers.Api;

[Authorize]
[ApiController]
[Route("api/userprofiles")]
public class UserProfilesApiController : ControllerBase
{
    private readonly AppDbContext _db;

    public UserProfilesApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserProfile>>> GetAll(CancellationToken ct) =>
        Ok(await _db.UserProfiles.AsNoTracking().OrderBy(p => p.DisplayName).ToListAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserProfile>> Get(int id, CancellationToken ct)
    {
        var p = await _db.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        return p == null ? NotFound() : Ok(p);
    }

    [HttpPost]
    public async Task<ActionResult<UserProfile>> Post([FromBody] UserProfile p, CancellationToken ct)
    {
        _db.UserProfiles.Add(p);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(Get), new { id = p.Id }, p);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] UserProfile p, CancellationToken ct)
    {
        if (id != p.Id) return BadRequest();
        var e = await _db.UserProfiles.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e == null) return NotFound();
        e.DisplayName = p.DisplayName;
        e.Email = p.Email;
        e.IdentityUserId = p.IdentityUserId;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var e = await _db.UserProfiles.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e == null) return NotFound();
        _db.UserProfiles.Remove(e);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
