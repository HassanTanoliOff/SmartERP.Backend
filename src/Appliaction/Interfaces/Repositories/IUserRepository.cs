using Core.Entities;
using Core.Enums;

namespace Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(int id);
    IQueryable<User> Query();
    Task AddAsync(User user);
    void Update(User user);
    Task<bool> ExistsByRoleAsync(UserRoles roles);
    Task<List<T>> ToListAsync<T>(IQueryable<T> query);
    Task<int> CountAsync<T>(IQueryable<T> query);
}
