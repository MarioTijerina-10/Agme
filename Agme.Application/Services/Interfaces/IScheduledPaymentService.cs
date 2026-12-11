// Agme.Application/Servicios/Interfaces/IScheduledPaymentService.cs
using Agme.Application.Common;
using Agme.Domain.Models;

namespace Agme.Application.Services.Interfaces;

public interface IScheduledPaymentService
{
    Task<IReadOnlyList<ScheduledPayment>> GetAllAsync(CancellationToken ct = default);
    Task<ServiceResult<ScheduledPayment>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ServiceResult<ScheduledPayment>> CreateAsync(ScheduledPayment scheduledPayment, CancellationToken ct = default);
    Task<ServiceResult> UpdateAsync(int id, ScheduledPayment scheduledPayment, CancellationToken ct = default);
    Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default);
}