using PaymentsAPI.Domain.Entities;

namespace PaymentsAPI.Domain.Interfaces;

public interface IPaymentRepository
{
    Task AddAsync(Payment payment);

    Task<Payment?> GetByIdAsync(Guid id);

    Task SaveChangesAsync();
}