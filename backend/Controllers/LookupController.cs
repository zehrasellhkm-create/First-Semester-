using LabAccess.Api.Data;
using LabAccess.Api.Dtos;
using LabAccess.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabAccess.Api.Controllers;

// Справочники для выпадающих списков на экранах (только чтение)
[ApiController]
[Authorize]
[Route("api")]
[Produces("application/json")]
public class LookupController : ControllerBase
{
    private readonly AppDbContext _db;

    public LookupController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/laboratories -> справочник лабораторий (форма создания)
    [HttpGet("laboratories")]
    [ProducesResponseType(typeof(IEnumerable<LookupItem>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<LookupItem>>> GetLaboratories()
    {
        var items = await _db.Laboratories.AsNoTracking().OrderBy(x => x.Id)
            .Select(x => new LookupItem { Id = x.Id, Name = x.Name })
            .ToListAsync();
        return Ok(items);
    }

    // GET /api/engineers -> кого можно назначить исполнителем (видит заведующий)
    [HttpGet("engineers")]
    [Authorize(Roles = UserRole.Head)]
    [ProducesResponseType(typeof(IEnumerable<LookupItem>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<LookupItem>>> GetEngineers()
    {
        var items = await _db.Users.AsNoTracking().Where(x => x.RoleId == RoleIds.Engineer).OrderBy(x => x.Id)
            .Select(x => new LookupItem { Id = x.Id, Name = x.FullName })
            .ToListAsync();
        return Ok(items);
    }
}
