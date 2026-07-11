using PaymentsAPI.Application.Interfaces;
using PaymentsAPI.Contracts.Requests;
using PaymentsAPI.Contracts.Responses;
using PaymentsAPI.Domain.Entities;
using PaymentsAPI.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace PaymentsAPI.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _repository;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(
    IPaymentRepository repository,
    ILogger<PaymentService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<PaymentResponse> ProcessAsync(
        ProcessPaymentRequest request)
    {


        _logger.LogInformation(
            "Iniciando processamento do pagamento. Valor: {Amount}",
            request.Amount);


        var payment = new Payment(
            request.UserId,
            request.GameId,
            request.Amount);

        if (request.Amount <= 5000)
        {
            _logger.LogInformation(
"Pagamento aprovado. Id: {PaymentId}",
payment.Id);

            payment.Approve();
        }
        else
        {
            _logger.LogWarning(
    "Pagamento rejeitado. Id: {PaymentId}",
    payment.Id);

            payment.Reject();
        }

        await _repository.AddAsync(payment);

        await _repository.SaveChangesAsync();



        return new PaymentResponse(
            payment.Id,
            payment.UserId,
            payment.GameId,
            payment.Amount,
            payment.Status);
    }

    public async Task<PaymentResponse?> GetByIdAsync(
        Guid id)
    {
        var payment =
            await _repository.GetByIdAsync(id);

        if (payment is null)
        {
            return null;
        }

        return new PaymentResponse(
            payment.Id,
            payment.UserId,
            payment.GameId,
            payment.Amount,
            payment.Status);
    }
}