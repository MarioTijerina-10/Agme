// Agme.Application/Servicios/PaymentService.cs
using Agme.Application.Common;
using Agme.Application.Services.Interfaces;
using Agme.Domain.Models;
using Agme.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Agme.Application.Servicios;

public class PaymentService : IPaymentService
{
    private readonly AgmeDbContext _context;

    public PaymentService(AgmeDbContext context) => _context = context;

    public async Task<IReadOnlyList<Payment>> GetAllAsync(CancellationToken ct = default) =>
        await _context.Payments
            .AsNoTracking()
            .Include(p => p.RecurringPayment)
            .Include(p => p.ScheduledPayment)
            .Include(p => p.Provider)
            .Include(p => p.Category)
            .ToListAsync(ct);

    public async Task<ServiceResult<Payment>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await _context.Payments
            .AsNoTracking()
            .Include(p => p.RecurringPayment)
            .Include(p => p.ScheduledPayment)
            .Include(p => p.Provider)
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        return item is null
            ? ServiceResult<Payment>.NotFound()
            : ServiceResult<Payment>.Ok(item);
    }

    public async Task<ServiceResult<Payment>> CreateAsync(Payment payment, CancellationToken ct = default)
    {
        var error = await ValidateReferencesAsync(payment, ct);
        if (error is not null)
            return ServiceResult<Payment>.Validation(error);

        _context.Payments.Add(payment);
        await _context.SaveChangesAsync(ct);
        return ServiceResult<Payment>.Ok(payment);
    }

    public async Task<ServiceResult> UpdateAsync(int id, Payment payment, CancellationToken ct = default)
    {
        if (id != payment.Id)
            return ServiceResult.Validation("El id de la URL no coincide con el cuerpo.");

        if (!await _context.Payments.AnyAsync(p => p.Id == id, ct))
            return ServiceResult.NotFound();

        var error = await ValidateReferencesAsync(payment, ct);
        if (error is not null)
            return ServiceResult.Validation(error);

        _context.Entry(payment).State = EntityState.Modified;
        await _context.SaveChangesAsync(ct);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await _context.Payments.FindAsync([id], ct);
        if (item is null)
            return ServiceResult.NotFound();

        _context.Payments.Remove(item);
        await _context.SaveChangesAsync(ct);
        return ServiceResult.Ok();
    }

    private async Task<string?> ValidateReferencesAsync(Payment payment, CancellationToken ct)
    {
        if (payment.FkRecurringPayment is not null && payment.FkScheduledPayment is not null)
            return "Un pago no puede pertenecer a un pago recurrente y a un pago programado al mismo tiempo.";

        if (!await _context.Providers.AnyAsync(p => p.Id == payment.FkProvider, ct))
            return "El proveedor indicado no existe.";

        if (!await _context.Categories.AnyAsync(c => c.Id == payment.FkCategory, ct))
            return "La categoría indicada no existe.";

        if (payment.FkRecurringPayment is int recurringId &&
            !await _context.RecurringPayments.AnyAsync(r => r.Id == recurringId, ct))
            return "El pago recurrente indicado no existe.";

        if (payment.FkScheduledPayment is int scheduledId &&
            !await _context.ScheduledPayments.AnyAsync(s => s.Id == scheduledId, ct))
            return "El pago programado indicado no existe.";

        return null;
    }
}