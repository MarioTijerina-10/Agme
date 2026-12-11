using Agme.Domain.Models;
using Agme.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Agme.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly AgmeDbContext _context;

    public PaymentsController(AgmeDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Payment>>> GetAll() =>
        await _context.Payments
            .AsNoTracking()
            .Include(p => p.RecurringPayment)
            .Include(p => p.ScheduledPayment)
            .Include(p => p.Provider)
            .Include(p => p.Category)
            .ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Payment>> GetById(int id)
    {
        var item = await _context.Payments
            .AsNoTracking()
            .Include(p => p.RecurringPayment)
            .Include(p => p.ScheduledPayment)
            .Include(p => p.Provider)
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Payment>> Create(Payment payment)
    {
        _context.Payments.Add(payment);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("Alguna de las llaves foráneas (pago recurrente, pago programado, proveedor o categoría) no existe.");
        }
        return CreatedAtAction(nameof(GetById), new { id = payment.Id }, payment);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Payment payment)
    {
        if (id != payment.Id) return BadRequest("El id de la URL no coincide con el cuerpo.");
        if (!await _context.Payments.AnyAsync(p => p.Id == id)) return NotFound();

        _context.Entry(payment).State = EntityState.Modified;
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("Alguna de las llaves foráneas (pago recurrente, pago programado, proveedor o categoría) no existe.");
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Payments.FindAsync(id);
        if (item is null) return NotFound();

        _context.Payments.Remove(item);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}