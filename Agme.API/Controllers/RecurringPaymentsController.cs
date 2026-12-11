using Agme.Domain.Models;
using Agme.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Agme.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecurringPaymentsController : ControllerBase
{
    private readonly AgmeDbContext _context;

    public RecurringPaymentsController(AgmeDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RecurringPayment>>> GetAll() =>
        await _context.RecurringPayments
            .AsNoTracking()
            .Include(r => r.UrgencyLevel)
            .Include(r => r.Recurrency)
            .Include(r => r.Provider)
            .Include(r => r.Category)
            .ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RecurringPayment>> GetById(int id)
    {
        var item = await _context.RecurringPayments
            .AsNoTracking()
            .Include(r => r.UrgencyLevel)
            .Include(r => r.Recurrency)
            .Include(r => r.Provider)
            .Include(r => r.Category)
            .FirstOrDefaultAsync(r => r.Id == id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<RecurringPayment>> Create(RecurringPayment recurringPayment)
    {
        _context.RecurringPayments.Add(recurringPayment);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("Alguna de las llaves foráneas (urgencia, recurrencia, proveedor o categoría) no existe.");
        }
        return CreatedAtAction(nameof(GetById), new { id = recurringPayment.Id }, recurringPayment);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, RecurringPayment recurringPayment)
    {
        if (id != recurringPayment.Id) return BadRequest("El id de la URL no coincide con el cuerpo.");
        if (!await _context.RecurringPayments.AnyAsync(r => r.Id == id)) return NotFound();

        _context.Entry(recurringPayment).State = EntityState.Modified;
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("Alguna de las llaves foráneas (urgencia, recurrencia, proveedor o categoría) no existe.");
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.RecurringPayments.FindAsync(id);
        if (item is null) return NotFound();

        _context.RecurringPayments.Remove(item);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict("No se puede eliminar: el pago recurrente tiene pagos registrados.");
        }
        return NoContent();
    }
}