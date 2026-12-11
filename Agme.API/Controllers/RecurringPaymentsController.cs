// Agme.API/Controllers/RecurringPaymentsController.cs
using Agme.Application.Common;
using Agme.Application.Services.Interfaces;
using Agme.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Agme.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecurringPaymentsController : ControllerBase
{
    private readonly IRecurringPaymentService _service;

    public RecurringPaymentsController(IRecurringPaymentService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RecurringPayment>>> GetAll(CancellationToken ct) =>
        Ok(await _service.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RecurringPayment>> GetById(int id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<RecurringPayment>> Create(RecurringPayment recurringPayment, CancellationToken ct)
    {
        var result = await _service.CreateAsync(recurringPayment, ct);
        if (!result.IsSuccess)
            return BadRequest(result.Error);

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, RecurringPayment recurringPayment, CancellationToken ct) =>
        ToActionResult(await _service.UpdateAsync(id, recurringPayment, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        ToActionResult(await _service.DeleteAsync(id, ct));

    private IActionResult ToActionResult(ServiceResult result) => result.ErrorType switch
    {
        ServiceErrorType.None => NoContent(),
        ServiceErrorType.NotFound => NotFound(),
        ServiceErrorType.Validation => BadRequest(result.Error),
        ServiceErrorType.Conflict => Conflict(result.Error),
        _ => StatusCode(500)
    };
}