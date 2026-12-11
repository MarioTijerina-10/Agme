// Agme.API/Controllers/CategoriesController.cs
using Agme.Application.Services.Interfaces;
using Agme.Application.Common;
using Agme.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Agme.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoriesController(ICategoryService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Category>>> GetAll(CancellationToken ct) =>
        Ok(await _service.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Category>> GetById(int id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<Category>> Create(Category category, CancellationToken ct)
    {
        var result = await _service.CreateAsync(category, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Category category, CancellationToken ct)
    {
        var result = await _service.UpdateAsync(id, category, ct);
        return ToActionResult(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _service.DeleteAsync(id, ct);
        return ToActionResult(result);
    }

    private IActionResult ToActionResult(ServiceResult result) => result.ErrorType switch
    {
        ServiceErrorType.None => NoContent(),
        ServiceErrorType.NotFound => NotFound(),
        ServiceErrorType.Validation => BadRequest(result.Error),
        ServiceErrorType.Conflict => Conflict(result.Error),
        _ => StatusCode(500)
    };
}