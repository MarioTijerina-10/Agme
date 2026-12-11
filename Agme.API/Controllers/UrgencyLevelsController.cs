using Agme.Domain.Models;
using Agme.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Agme.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UrgencyLevelsController : ControllerBase
{
    private readonly AgmeDbContext _context;

    public UrgencyLevelsController(AgmeDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UrgencyLevel>>> GetAll() =>
        await _context.UrgencyLevels.AsNoTracking().ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UrgencyLevel>> GetById(int id)
    {
        var item = await _context.UrgencyLevels.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<UrgencyLevel>> Create(UrgencyLevel urgencyLevel)
    {
        _context.UrgencyLevels.Add(urgencyLevel);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = urgencyLevel.Id }, urgencyLevel);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UrgencyLevel urgencyLevel)
    {
        if (id != urgencyLevel.Id) return BadRequest("El id de la URL no coincide con el cuerpo.");
        if (!await _context.UrgencyLevels.AnyAsync(u => u.Id == id)) return NotFound();

        _context.Entry(urgencyLevel).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.UrgencyLevels.FindAsync(id);
        if (item is null) return NotFound();

        _context.UrgencyLevels.Remove(item);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict("No se puede eliminar: el nivel de urgencia está en uso por pagos recurrentes.");
        }
        return NoContent();
    }
}