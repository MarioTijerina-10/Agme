using Agme.Domain.Models;
using Agme.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Agme.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecurrenciesController : ControllerBase
{
    private readonly AgmeDbContext _context;

    public RecurrenciesController(AgmeDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Recurrency>>> GetAll() =>
        await _context.Recurrencies.AsNoTracking().ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Recurrency>> GetById(int id)
    {
        var item = await _context.Recurrencies.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Recurrency>> Create(Recurrency recurrency)
    {
        _context.Recurrencies.Add(recurrency);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = recurrency.Id }, recurrency);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Recurrency recurrency)
    {
        if (id != recurrency.Id) return BadRequest("El id de la URL no coincide con el cuerpo.");
        if (!await _context.Recurrencies.AnyAsync(r => r.Id == id)) return NotFound();

        _context.Entry(recurrency).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Recurrencies.FindAsync(id);
        if (item is null) return NotFound();

        _context.Recurrencies.Remove(item);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict("No se puede eliminar: la recurrencia está en uso por pagos recurrentes.");
        }
        return NoContent();
    }
}