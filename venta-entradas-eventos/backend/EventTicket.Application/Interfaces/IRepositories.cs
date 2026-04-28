using EventTicket.Domain.Entities;

namespace EventTicket.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(Guid id);
    Task AddAsync(User user);
}

public interface IEventRepository
{
    Task<Event?> GetByIdAsync(Guid id);
    Task<List<Event>> GetAllAsync();
    Task<List<Event>> SearchAsync(string? name, DateTime? from, DateTime? to, Guid? categoryId, Guid? venueId);
    Task AddAsync(Event entity);
    Task UpdateAsync(Event entity);
    Task DeleteAsync(Event entity);
}

public interface ITicketRepository
{
    Task AddAsync(Ticket ticket);
    Task<Ticket?> GetByIdAsync(Guid id);
    Task<List<Ticket>> GetByUserAsync(Guid userId);
}
