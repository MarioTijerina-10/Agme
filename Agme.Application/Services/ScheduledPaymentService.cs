// Agme.Application/Servicios/ScheduledPaymentService.cs
using Agme.Application.Common;
using Agme.Application.Services.Interfaces;
using Agme.Domain.Models;
using Agme.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Agme.Application.Servicios;

public class ScheduledPaymentService : IScheduledPaymentService
{
    private readonly AgmeDbContext _context;

    public ScheduledPaymentService(AgmeDbContext context) => _context = context;

    public async Task<IReadOnlyList<ScheduledPayment>> GetAllAsync(CancellationToken ct = default) =>
        await _context.ScheduledPayments
            .AsNoTracking()
            .Include(s => s.Provider)
            .Include(s => s.Category)
            .ToListAsync(ct);

    public async Task<ServiceResult<ScheduledPayment>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await _context.ScheduledPayments
            .AsNoTracking()
            .Include(s => s.Provider)
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        return item is null
            ? ServiceResult<ScheduledPayment>.NotFound()
            : ServiceResult<ScheduledPayment>.Ok(item);
    }

    public async Task<ServiceResult<ScheduledPayment>> CreateAsync(ScheduledPayment scheduledPayment, CancellationToken ct = default)
    {
        var error = await ValidateReferencesAsync(scheduledPayment, ct);
        if (error is not null)
            return ServiceResult<ScheduledPayment>.Validation(error);

        _context.ScheduledPayments.Add(scheduledPayment);
        await _context.SaveChangesAsync(ct);
        return ServiceResult<ScheduledPayment>.Ok(scheduledPayment);
    }

    public async Task<ServiceResult> UpdateAsync(int id, ScheduledPayment scheduledPayment, CancellationToken ct = default)
    {
        if (id != scheduledPayment.Id)
            return ServiceResult.Validation("El id de la URL no coincide con el cuerpo.");

        if (!await _context.ScheduledPayments.AnyAsync(s => s.Id == id, ct))
            return ServiceResult.NotFound();

        var error = await ValidateReferencesAsync(scheduledPayment, ct);
        if (error is not null)
            return ServiceResult.Validation(error);

        _context.Entry(scheduledPayment).State = EntityState.Modified;
        await _context.SaveChangesAsync(ct);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await _context.ScheduledPayments.FindAsync([id], ct);
        if (item is null)
            return ServiceResult.NotFound();

        _context.ScheduledPayments.Remove(item);
        try
        {
            await _context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            return ServiceResult.Conflict("No se puede eliminar: el pago programado tiene pagos registrados.");
        }
        return ServiceResult.Ok();
    }

    private async Task<string?> ValidateReferencesAsync(ScheduledPayment scheduledPayment, CancellationToken ct)
    {
        if (!await _context.Providers.AnyAsync(p => p.Id == scheduledPayment.FkProvider, ct))
            return "El proveedor indicado no existe.";

        if (!await _context.Categories.AnyAsync(c => c.Id == scheduledPayment.FkCategory, ct))
            return "La categoría indicada no existe.";

        return null;
    }
}