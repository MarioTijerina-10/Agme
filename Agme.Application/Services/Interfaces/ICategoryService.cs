// Agme.Application/Servicios/Interfaces/ICategoryService.cs
using Agme.Application.Common;
using Agme.Domain.Models;

namespace Agme.Application.Services.Interfaces;

public interface ICategoryService
{
    Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default);
    Task<ServiceResult<Category>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ServiceResult<Category>> CreateAsync(Category category, CancellationToken ct = default);
    Task<ServiceResult> UpdateAsync(int id, Category category, CancellationToken ct = default);
    Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default);
}