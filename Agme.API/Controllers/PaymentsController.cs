using Agme.Application.Common;
using Agme.Application.Services.Interfaces;
using Agme.Domain.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _service;

    public PaymentsController(IPaymentService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Payment>>> GetAll(CancellationToken ct) =>
        Ok(await _service.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Payment>> GetById(int id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<Payment>> Create(Payment payment, CancellationToken ct)
    {
        var result = await _service.CreateAsync(payment, ct);
        if (!result.IsSuccess)
            return BadRequest(result.Error);

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Payment payment, CancellationToken ct) =>
        ToActionResult(await _service.UpdateAsync(id, payment, ct));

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