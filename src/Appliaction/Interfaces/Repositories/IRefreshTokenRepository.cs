using Core.Entities;

namespace Application.Interfaces;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetActiveByHashAsync(string hash);
    Task AddAsync(RefreshToken token);
    Task SaveChangesAsync();
}
