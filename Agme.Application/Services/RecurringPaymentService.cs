// Agme.Application/Servicios/RecurringPaymentService.cs
using Agme.Application.Common;
using Agme.Application.Services.Interfaces;
using Agme.Domain.Models;
using Agme.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Agme.Application.Servicios;

public class RecurringPaymentService : IRecurringPaymentService
{
    private readonly AgmeDbContext _context;

    public RecurringPaymentService(AgmeDbContext context) => _context = context;

    public async Task<IReadOnlyList<RecurringPayment>> GetAllAsync(CancellationToken ct = default) =>
        await _context.RecurringPayments
            .AsNoTracking()
            .Include(r => r.UrgencyLevel)
            .Include(r => r.Recurrency)
            .Include(r => r.Provider)
            .Include(r => r.Category)
            .ToListAsync(ct);

    public async Task<ServiceResult<RecurringPayment>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await _context.RecurringPayments
            .AsNoTracking()
            .Include(r => r.UrgencyLevel)
            .Include(r => r.Recurrency)
            .Include(r => r.Provider)
            .Include(r => r.Category)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

        return item is null
            ? ServiceResult<RecurringPayment>.NotFound()
            : ServiceResult<RecurringPayment>.Ok(item);
    }

    public async Task<ServiceResult<RecurringPayment>> CreateAsync(RecurringPayment recurringPayment, CancellationToken ct = default)
    {
        var error = await ValidateReferencesAsync(recurringPayment, ct);
        if (error is not null)
            return ServiceResult<RecurringPayment>.Validation(error);

        _context.RecurringPayments.Add(recurringPayment);
        await _context.SaveChangesAsync(ct);
        return ServiceResult<RecurringPayment>.Ok(recurringPayment);
    }

    public async Task<ServiceResult> UpdateAsync(int id, RecurringPayment recurringPayment, CancellationToken ct = default)
    {
        if (id != recurringPayment.Id)
            return ServiceResult.Validation("El id de la URL no coincide con el cuerpo.");

        if (!await _context.RecurringPayments.AnyAsync(r => r.Id == id, ct))
            return ServiceResult.NotFound();

        var error = await ValidateReferencesAsync(recurringPayment, ct);
        if (error is not null)
            return ServiceResult.Validation(error);

        _context.Entry(recurringPayment).State = EntityState.Modified;
        await _context.SaveChangesAsync(ct);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await _context.RecurringPayments.FindAsync([id], ct);
        if (item is null)
            return ServiceResult.NotFound();

        _context.RecurringPayments.Remove(item);
        try
        {
            await _context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            return ServiceResult.Conflict("No se puede eliminar: el pago recurrente tiene pagos registrados.");
        }
        return ServiceResult.Ok();
    }

    private async Task<string?> ValidateReferencesAsync(RecurringPayment recurringPayment, CancellationToken ct)
    {
        if (!await _context.UrgencyLevels.AnyAsync(u => u.Id == recurringPayment.UrgencyLevelId, ct))
            return "El nivel de urgencia indicado no existe.";

        if (!await _context.Recurrencies.AnyAsync(r => r.Id == recurringPayment.FkRecurrency, ct))
            return "La recurrencia indicada no existe.";

        if (!await _context.Providers.AnyAsync(p => p.Id == recurringPayment.FkProvider, ct))
            return "El proveedor indicado no existe.";

        if (!await _context.Categories.AnyAsync(c => c.Id == recurringPayment.FkCategory, ct))
            return "La categoría indicada no existe.";

        return null;
    }
}