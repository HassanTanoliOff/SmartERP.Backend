using Application.Interfaces;
using Core.Entities;
using Infra.DBContext;
using Microsoft.EntityFrameworkCore;

namespace Infra.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AppDbContext _dbContext;

    public RefreshTokenRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<RefreshToken?> GetActiveByHashAsync(string hash)
    {
        var now = DateTime.UtcNow;
        var token = await _dbContext
            .RefreshTokens.Include(x => x.User)
            .FirstOrDefaultAsync(t =>
                t.TokenHash == hash && t.RevokedAt == null && t.ExpiresAt > now
            );
        return token;
    }

    public async Task AddAsync(RefreshToken token)
    {
        await _dbContext.RefreshTokens.AddAsync(token);
    }

    public async Task SaveChangesAsync()
    {
        await _dbContext.SaveChangesAsync();
    }
}
