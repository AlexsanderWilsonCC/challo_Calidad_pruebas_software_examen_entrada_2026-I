namespace EventTicket.Domain.Entities;

public class Purchase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;
}
