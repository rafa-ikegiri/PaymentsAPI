namespace PaymentsAPI.Domain.Entities;

public class Payment
{
    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public Guid GameId { get; private set; }

    public decimal Amount { get; private set; }

    public string Status { get; private set; } = string.Empty;

    public DateTime CreatedAt { get; private set; }

    private Payment()
    {
    }

    public Payment(
        Guid userId,
        Guid gameId,
        decimal amount)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        GameId = gameId;
        Amount = amount;
        Status = "Pending";
        CreatedAt = DateTime.UtcNow;
    }

    public void Approve()
    {
        Status = "Approved";
    }

    public void Reject()
    {
        Status = "Rejected";
    }
}