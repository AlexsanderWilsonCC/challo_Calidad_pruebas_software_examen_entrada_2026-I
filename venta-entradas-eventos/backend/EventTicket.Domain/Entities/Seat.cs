namespace EventTicket.Domain.Entities;

public class Seat
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public string Label { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;
}
