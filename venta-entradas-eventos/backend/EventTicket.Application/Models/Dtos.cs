namespace EventTicket.Application.Models;

public record RegisterRequest(string FullName, string Email, string Password, string Role = "USER");
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, string Email, string Role);
public record EventRequest(string Name, string Description, DateTime Date, Guid CategoryId, Guid VenueId, decimal BasePrice);
public record EventFilter(string? Name, DateTime? FromDate, DateTime? ToDate, Guid? CategoryId, Guid? VenueId);
public record TicketPurchaseRequest(Guid EventId, Guid UserId, Guid? SeatId);
public record ReportRequest(Guid? EventId, DateTime? FromDate, DateTime? ToDate);
