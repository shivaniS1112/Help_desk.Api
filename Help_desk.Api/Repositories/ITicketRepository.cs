using Help_desk.Api.Entities;

namespace Help_desk.Api.Repositories;

public interface ITicketRepository
{
    Task<(List<Ticket> Items, int Total)> SearchAsync(
        TicketStatus? status, string? search, int page, int pageSize);
    Task<Ticket?> GetByIdAsync(int id);
    void Add(Ticket ticket);
    Task SaveChangesAsync();
}