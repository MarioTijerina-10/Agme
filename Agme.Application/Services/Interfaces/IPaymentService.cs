// Agme.Application/Servicios/Interfaces/IPaymentService.cs
using Agme.Application.Common;
using Agme.Domain.Models;

namespace Agme.Application.Services.Interfaces;

public interface IPaymentService
{
    Task<IReadOnlyList<Payment>> GetAllAsync(CancellationToken ct = default);
    Task<ServiceResult<Payment>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ServiceResult<Payment>> CreateAsync(Payment payment, CancellationToken ct = default);
    Task<ServiceResult> UpdateAsync(int id, Payment payment, CancellationToken ct = default);
    Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default);
}