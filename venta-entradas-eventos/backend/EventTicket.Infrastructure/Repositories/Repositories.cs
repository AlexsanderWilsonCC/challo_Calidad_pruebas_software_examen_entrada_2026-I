using EventTicket.Application.Interfaces;
using EventTicket.Domain.Entities;
using EventTicket.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventTicket.Infrastructure.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task AddAsync(User user) { db.Users.Add(user); return db.SaveChangesAsync(); }
    public Task<User?> GetByEmailAsync(string email) => db.Users.FirstOrDefaultAsync(x => x.Email == email);
    public Task<User?> GetByIdAsync(Guid id) => db.Users.FindAsync(id).AsTask();
}

public class EventRepository(AppDbContext db) : IEventRepository
{
    public Task AddAsync(Event entity) { db.Events.Add(entity); return db.SaveChangesAsync(); }
    public Task DeleteAsync(Event entity) { db.Events.Remove(entity); return db.SaveChangesAsync(); }
    public Task<List<Event>> GetAllAsync() => db.Events.ToListAsync();
    public Task<Event?> GetByIdAsync(Guid id) => db.Events.FindAsync(id).AsTask();
    public Task UpdateAsync(Event entity) { db.Events.Update(entity); return db.SaveChangesAsync(); }
    public Task<List<Event>> SearchAsync(string? name, DateTime? from, DateTime? to, Guid? categoryId, Guid? venueId)
    {
        var q = db.Events.AsQueryable();
        if (!string.IsNullOrWhiteSpace(name)) q = q.Where(e => EF.Functions.Like(e.Name, $"%{name}%"));
        if (from.HasValue) q = q.Where(e => e.Date >= from.Value);
        if (to.HasValue) q = q.Where(e => e.Date <= to.Value);
        if (categoryId.HasValue) q = q.Where(e => e.CategoryId == categoryId.Value);
        if (venueId.HasValue) q = q.Where(e => e.VenueId == venueId.Value);
        return q.ToListAsync();
    }
}

public class TicketRepository(AppDbContext db) : ITicketRepository
{
    public Task AddAsync(Ticket ticket) { db.Tickets.Add(ticket); return db.SaveChangesAsync(); }
    public Task<Ticket?> GetByIdAsync(Guid id) => db.Tickets.FindAsync(id).AsTask();
    public Task<List<Ticket>> GetByUserAsync(Guid userId) => db.Tickets.Where(t => t.UserId == userId).ToListAsync();
}
