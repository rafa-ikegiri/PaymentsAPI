namespace PaymentsAPI.Contracts.Requests;

public record ProcessPaymentRequest(
    Guid UserId,
    Guid GameId,
    decimal Amount);