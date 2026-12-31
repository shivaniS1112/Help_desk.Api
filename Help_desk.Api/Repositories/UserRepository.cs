using Help_desk.Api.Data;
using Help_desk.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Help_desk.Api.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    // Users has no query filter, so filter by tenant here
    public Task<List<User>> GetByTenantAsync(int tenantId) =>
        db.Users.AsNoTracking()
            .Where(u => u.TenantId == tenantId)
            .OrderBy(u => u.FullName)
            .ToListAsync();

    public Task<bool> EmailExistsAsync(string email) =>
        db.Users.AnyAsync(u => u.Email == email);

    public void Add(User user) => db.Users.Add(user);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}