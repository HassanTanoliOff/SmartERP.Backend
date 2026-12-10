using Application.DTOs;

namespace Application.Interfaces;

public interface IAuthService
{
    // Services return data. HTTP status codes and ProblemDetails are handled by the API layer.
    Task<TokenResponse> RefreshAsync(RefreshRequest request);
    Task<TokenResponse> LoginAsync(LoginRequest request);
}
