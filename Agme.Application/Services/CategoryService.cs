// Agme.Application/Servicios/CategoryService.cs
using Agme.Application.Common;
using Agme.Application.Services.Interfaces;
using Agme.Domain.Models;
using Agme.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Agme.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly AgmeDbContext _context;

    public CategoryService(AgmeDbContext context) => _context = context;

    public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default) =>
        await _context.Categories.AsNoTracking().ToListAsync(ct);

    public async Task<ServiceResult<Category>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        return item is null
            ? ServiceResult<Category>.NotFound()
            : ServiceResult<Category>.Ok(item);
    }

    public async Task<ServiceResult<Category>> CreateAsync(Category category, CancellationToken ct = default)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync(ct);
        return ServiceResult<Category>.Ok(category);
    }

    public async Task<ServiceResult> UpdateAsync(int id, Category category, CancellationToken ct = default)
    {
        if (id != category.Id)
            return ServiceResult.Validation("El id de la URL no coincide con el cuerpo.");

        if (!await _context.Categories.AnyAsync(c => c.Id == id, ct))
            return ServiceResult.NotFound();

        _context.Entry(category).State = EntityState.Modified;
        await _context.SaveChangesAsync(ct);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await _context.Categories.FindAsync([id], ct);
        if (item is null)
            return ServiceResult.NotFound();

        _context.Categories.Remove(item);
        try
        {
            await _context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            return ServiceResult.Conflict("No se puede eliminar: la categoría tiene proveedores o pagos asociados.");
        }
        return ServiceResult.Ok();
    }
}