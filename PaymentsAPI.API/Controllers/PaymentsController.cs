using Microsoft.AspNetCore.Mvc;
using PaymentsAPI.Application.Interfaces;
using PaymentsAPI.Contracts.Requests;
using Microsoft.AspNetCore.Authorization;

namespace PaymentsAPI.API.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(
        IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }


    [Authorize(Roles = "Admin")]
    [HttpPost("process")]
    public async Task<IActionResult> Process(
        ProcessPaymentRequest request)
    {
        var payment =
            await _paymentService.ProcessAsync(
                request);

        return Ok(payment);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id)
    {
        var payment =
            await _paymentService.GetByIdAsync(id);

        if (payment is null)
        {
            return NotFound();
        }

        return Ok(payment);
    }
}