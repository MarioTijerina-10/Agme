using Agme.Domain.Models;
using Agme.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Agme.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScheduledPaymentsController : ControllerBase
{
    private readonly AgmeDbContext _context;

    public ScheduledPaymentsController(AgmeDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ScheduledPayment>>> GetAll() =>
        await _context.ScheduledPayments
            .AsNoTracking()
            .Include(s => s.Provider)
            .Include(s => s.Category)
            .ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ScheduledPayment>> GetById(int id)
    {
        var item = await _context.ScheduledPayments
            .AsNoTracking()
            .Include(s => s.Provider)
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<ScheduledPayment>> Create(ScheduledPayment scheduledPayment)
    {
        _context.ScheduledPayments.Add(scheduledPayment);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("El proveedor o la categoría indicados no existen.");
        }
        return CreatedAtAction(nameof(GetById), new { id = scheduledPayment.Id }, scheduledPayment);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ScheduledPayment scheduledPayment)
    {
        if (id != scheduledPayment.Id) return BadRequest("El id de la URL no coincide con el cuerpo.");
        if (!await _context.ScheduledPayments.AnyAsync(s => s.Id == id)) return NotFound();

        _context.Entry(scheduledPayment).State = EntityState.Modified;
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("El proveedor o la categoría indicados no existen.");
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.ScheduledPayments.FindAsync(id);
        if (item is null) return NotFound();

        _context.ScheduledPayments.Remove(item);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict("No se puede eliminar: el pago programado tiene pagos registrados.");
        }
        return NoContent();
    }
}