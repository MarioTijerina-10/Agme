// Agme.Application/Servicios/Interfaces/IRecurringPaymentService.cs
using Agme.Application.Common;
using Agme.Domain.Models;

namespace Agme.Application.Services.Interfaces;

public interface IRecurringPaymentService
{
    Task<IReadOnlyList<RecurringPayment>> GetAllAsync(CancellationToken ct = default);
    Task<ServiceResult<RecurringPayment>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ServiceResult<RecurringPayment>> CreateAsync(RecurringPayment recurringPayment, CancellationToken ct = default);
    Task<ServiceResult> UpdateAsync(int id, RecurringPayment recurringPayment, CancellationToken ct = default);
    Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default);
}