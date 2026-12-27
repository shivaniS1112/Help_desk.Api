using Help_desk.Api.Data;
using Help_desk.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Help_desk.Api.Repositories;

public class TicketRepository(AppDbContext db) : ITicketRepository
{
    public async Task<(List<Ticket> Items, int Total)> SearchAsync(
        TicketStatus? status, string? search, int page, int pageSize)
    {
        var query = db.Tickets.AsNoTracking();

        if (status is not null)
            query = query.Where(t => t.Status == status);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(t => t.Title.Contains(search));

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public Task<Ticket?> GetByIdAsync(int id) =>
        db.Tickets.FirstOrDefaultAsync(t => t.Id == id);

    public void Add(Ticket ticket) => db.Tickets.Add(ticket);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}