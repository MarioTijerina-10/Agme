using Agme.Domain.Models;
using Agme.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Agme.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProvidersController : ControllerBase
{
    private readonly AgmeDbContext _context;

    public ProvidersController(AgmeDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Provider>>> GetAll() =>
        await _context.Providers
            .AsNoTracking()
            .Include(p => p.Category)
            .ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Provider>> GetById(int id)
    {
        var item = await _context.Providers
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Provider>> Create(Provider provider)
    {
        _context.Providers.Add(provider);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("La categoría indicada no existe.");
        }
        return CreatedAtAction(nameof(GetById), new { id = provider.Id }, provider);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Provider provider)
    {
        if (id != provider.Id) return BadRequest("El id de la URL no coincide con el cuerpo.");
        if (!await _context.Providers.AnyAsync(p => p.Id == id)) return NotFound();

        _context.Entry(provider).State = EntityState.Modified;
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("La categoría indicada no existe.");
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Providers.FindAsync(id);
        if (item is null) return NotFound();

        _context.Providers.Remove(item);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict("No se puede eliminar: el proveedor tiene pagos asociados.");
        }
        return NoContent();
    }
}