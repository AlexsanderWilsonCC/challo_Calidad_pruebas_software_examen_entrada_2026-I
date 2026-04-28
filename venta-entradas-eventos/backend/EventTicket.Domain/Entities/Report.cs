namespace EventTicket.Domain.Entities;

public class Report
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Type { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    public string PayloadJson { get; set; } = "{}";
}
