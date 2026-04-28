namespace EventTicket.Domain.Entities;

public class Event
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public Guid CategoryId { get; set; }
    public Guid VenueId { get; set; }
    public decimal BasePrice { get; set; }
}
