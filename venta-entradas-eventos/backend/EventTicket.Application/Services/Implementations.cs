using EventTicket.Application.Interfaces;
using EventTicket.Application.Models;
using EventTicket.Domain.Common;
using EventTicket.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EventTicket.Application.Services;

public class AuthService(IUserRepository userRepo, IConfiguration config) : IAuthService
{
    public async Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request)
    {
        if (await userRepo.GetByEmailAsync(request.Email) is not null)
            return new(false, "Email already exists", null);

        var user = new User { FullName = request.FullName, Email = request.Email, PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password), Role = request.Role };
        await userRepo.AddAsync(user);
        var token = BuildToken(user);
        return new(true, "User created", new AuthResponse(token, user.Email, user.Role));
    }

    public async Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request)
    {
        var user = await userRepo.GetByEmailAsync(request.Email);
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return new(false, "Invalid credentials", null);

        var token = BuildToken(user);
        return new(true, "Authenticated", new AuthResponse(token, user.Email, user.Role));
    }

    private string BuildToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Email, user.Email), new Claim(ClaimTypes.Role, user.Role) };
        var token = new JwtSecurityToken(config["Jwt:Issuer"], config["Jwt:Audience"], claims, expires: DateTime.UtcNow.AddHours(12), signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public class EventService(IEventRepository repo) : IEventService
{
    public Task<Event> CreateAsync(EventRequest request)
    {
        var ev = new Event { Name = request.Name, Description = request.Description, Date = request.Date, CategoryId = request.CategoryId, VenueId = request.VenueId, BasePrice = request.BasePrice };
        return CreateCore(ev);
    }

    private async Task<Event> CreateCore(Event ev) { await repo.AddAsync(ev); return ev; }
    public Task<bool> DeleteAsync(Guid id) => DeleteCore(id);
    private async Task<bool> DeleteCore(Guid id){ var ev=await repo.GetByIdAsync(id); if(ev is null) return false; await repo.DeleteAsync(ev); return true; }
    public Task<List<Event>> GetAsync(EventFilter filter) => repo.SearchAsync(filter.Name, filter.FromDate, filter.ToDate, filter.CategoryId, filter.VenueId);
    public Task<Event?> GetByIdAsync(Guid id) => repo.GetByIdAsync(id);
    public async Task<Event?> UpdateAsync(Guid id, EventRequest request)
    { var ev=await repo.GetByIdAsync(id); if(ev is null) return null; ev.Name=request.Name; ev.Description=request.Description; ev.Date=request.Date; ev.CategoryId=request.CategoryId; ev.VenueId=request.VenueId; ev.BasePrice=request.BasePrice; await repo.UpdateAsync(ev); return ev; }
}

public class TicketService(ITicketRepository tickets) : ITicketService
{
    public async Task<Ticket> PurchaseAsync(TicketPurchaseRequest request)
    {
        var ticket = new Ticket { EventId = request.EventId, UserId = request.UserId, SeatId = request.SeatId, QrCode = Convert.ToBase64String(Guid.NewGuid().ToByteArray()), PdfPath = $"tickets/{Guid.NewGuid()}.pdf" };
        await tickets.AddAsync(ticket);
        return ticket;
    }

    public Task<Ticket?> GetAsync(Guid id) => tickets.GetByIdAsync(id);
    public Task<List<Ticket>> GetByUserAsync(Guid userId) => tickets.GetByUserAsync(userId);
}

public class ReportService(IEventRepository events, ITicketRepository tickets) : IReportService
{
    public async Task<object> SalesAsync(ReportRequest request)
    {
        var evs = await events.GetAllAsync();
        return new { TotalEvents = evs.Count, Filter = request };
    }

    public async Task<object> AttendanceAsync(ReportRequest request)
    {
        var sold = (await tickets.GetByUserAsync(request.EventId ?? Guid.Empty)).Count;
        return new { SoldTickets = sold, Filter = request };
    }
}
