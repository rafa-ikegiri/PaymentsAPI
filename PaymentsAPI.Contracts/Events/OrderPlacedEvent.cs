namespace PaymentsAPI.Contracts.Events;
public record OrderPlacedEvent(
    Guid UserId,
    Guid GameId,
    decimal Amount);