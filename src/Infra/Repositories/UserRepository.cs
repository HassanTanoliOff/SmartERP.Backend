using Application.Interfaces;
using Core.Entities;
using Core.Enums;
using Infra.DBContext;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DbSet<User> _dbSet;

    public UserRepository(AppDbContext dbContext)
    {
        _dbSet = dbContext.Set<User>();
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        // return await _dbContext.Users.FirstOrDefaultAsync(x => x.Email == email);
        return await _dbSet.FirstOrDefaultAsync(x => x.Email == email);
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public IQueryable<User> Query()
    {
        return _dbSet.AsQueryable();
    }

    public async Task AddAsync(User user)
    {
        await _dbSet.AddAsync(user);
    }

    public void Update(User user)
    {
        _dbSet.Update(user);
    }

    public async Task<bool> ExistsByRoleAsync(UserRoles roles)
    {
        return await _dbSet.AnyAsync(x => x.Role == roles && x.IsActive == true);
    }

    public async Task<List<T>> ToListAsync<T>(IQueryable<T> query)
    {
        return await query.ToListAsync();
    }

    public async Task<int> CountAsync<T>(IQueryable<T> query)
    {
        return await query.CountAsync();
    }
}
