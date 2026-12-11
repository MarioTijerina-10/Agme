// Agme.API/Controllers/ScheduledPaymentsController.cs
using Agme.Application.Common;
using Agme.Application.Services.Interfaces;
using Agme.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Agme.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScheduledPaymentsController : ControllerBase
{
    private readonly IScheduledPaymentService _service;

    public ScheduledPaymentsController(IScheduledPaymentService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ScheduledPayment>>> GetAll(CancellationToken ct) =>
        Ok(await _service.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ScheduledPayment>> GetById(int id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<ScheduledPayment>> Create(ScheduledPayment scheduledPayment, CancellationToken ct)
    {
        var result = await _service.CreateAsync(scheduledPayment, ct);
        if (!result.IsSuccess)
            return BadRequest(result.Error);

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ScheduledPayment scheduledPayment, CancellationToken ct) =>
        ToActionResult(await _service.UpdateAsync(id, scheduledPayment, ct));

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