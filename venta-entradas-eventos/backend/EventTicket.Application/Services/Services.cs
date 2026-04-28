using EventTicket.Application.Interfaces;
using EventTicket.Application.Models;
using EventTicket.Domain.Common;
using EventTicket.Domain.Entities;

namespace EventTicket.Application.Services;

public interface IAuthService
{
    Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request);
    Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request);
}

public interface IEventService
{
    Task<List<Event>> GetAsync(EventFilter filter);
    Task<Event?> GetByIdAsync(Guid id);
    Task<Event> CreateAsync(EventRequest request);
    Task<Event?> UpdateAsync(Guid id, EventRequest request);
    Task<bool> DeleteAsync(Guid id);
}

public interface ITicketService
{
    Task<Ticket> PurchaseAsync(TicketPurchaseRequest request);
    Task<List<Ticket>> GetByUserAsync(Guid userId);
    Task<Ticket?> GetAsync(Guid id);
}

public interface IReportService
{
    Task<object> SalesAsync(ReportRequest request);
    Task<object> AttendanceAsync(ReportRequest request);
}
