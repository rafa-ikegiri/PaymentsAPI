using PaymentsAPI.Contracts.Requests;
using PaymentsAPI.Contracts.Responses;

namespace PaymentsAPI.Application.Interfaces;

public interface IPaymentService
{
    Task<PaymentResponse> ProcessAsync(
        ProcessPaymentRequest request);

    Task<PaymentResponse?> GetByIdAsync(
        Guid id);
}