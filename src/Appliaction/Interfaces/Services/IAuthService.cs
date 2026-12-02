using Application.DTOs;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<TokenResponse?> RefreshAsync(string token);
    Task<TokenResponse> LoginAsync(string email, string password);
}
