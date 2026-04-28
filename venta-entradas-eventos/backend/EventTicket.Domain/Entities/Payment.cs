namespace EventTicket.Domain.Entities;

public class Payment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PurchaseId { get; set; }
    public string Status { get; set; } = "PENDING";
    public string Provider { get; set; } = "MANUAL";
}
