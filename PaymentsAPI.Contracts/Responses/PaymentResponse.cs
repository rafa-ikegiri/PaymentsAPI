namespace PaymentsAPI.Contracts.Responses;

public record PaymentResponse(
    Guid Id,
    Guid UserId,
    Guid GameId,
    decimal Amount,
    string Status);