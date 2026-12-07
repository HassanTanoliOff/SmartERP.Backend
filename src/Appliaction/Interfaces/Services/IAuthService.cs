using Application.DTOs;

namespace Application.Interfaces;

public interface IAuthService
{
    Task<TokenResponse?> RefreshAsync(RefreshRequest request);
    Task<TokenResponse> LoginAsync(LoginRequest request);
}
