namespace EventTicket.Domain.Entities;

public class Ticket
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public Guid UserId { get; set; }
    public Guid? SeatId { get; set; }
    public string QrCode { get; set; } = string.Empty;
    public string PdfPath { get; set; } = string.Empty;
    public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;
}
