using Help_desk.Api.Entities;

namespace Help_desk.Api.Repositories;

public interface IUserRepository    
{
    Task<List<User>> GetByTenantAsync(int tenantId);
    Task<bool> EmailExistsAsync(string email);
    void Add(User user);
    Task SaveChangesAsync();
}