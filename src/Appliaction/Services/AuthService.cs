using Application.DTOs;
using Application.Interfaces;
using Core.Entities;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly ITokenGenerator _tokenGenerator;
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    public AuthService(
        ITokenGenerator tokenGenerator,
        IRefreshTokenRepository refreshTokenRepository
    )
    {
        _tokenGenerator = tokenGenerator;
        _refreshTokenRepository = refreshTokenRepository;
    }

    public Task<TokenResponse> LoginAsync(string email, string password)
    {
        throw new NotImplementedException();
    }

    public async Task<TokenResponse?> RefreshAsync(string token)
    {
        var tokenHash = _tokenGenerator.HashToken(token);
        var oldToken = await _refreshTokenRepository.GetActiveByHashAsync(tokenHash);
        if (oldToken is null)
            return null;
        oldToken.RevokedAt = DateTime.UtcNow;
        var newRaw = await AddRefreshTokenAsync(oldToken.UserId);
        await _refreshTokenRepository.SaveChangesAsync();

        return new TokenResponse
        {
            AccessToken = _tokenGenerator.CreateAccessToken(
                oldToken.UserId,
                oldToken.UserId.ToString()
            ),
            RefreshToken = newRaw,
        };
    }

    private async Task<TokenResponse> CreateTokensAsync(int userId, string role)
    {
        var rawRefreshToken = await AddRefreshTokenAsync(userId);
        await _refreshTokenRepository.SaveChangesAsync();
        var accessToken = _tokenGenerator.CreateAccessToken(userId, role);
        return new TokenResponse { AccessToken = accessToken, RefreshToken = rawRefreshToken };
    }

    private async Task<string> AddRefreshTokenAsync(int userId)
    {
        var raw = _tokenGenerator.GenerateRefreshToken();
        await _refreshTokenRepository.AddAsync(
            new RefreshToken
            {
                TokenHash = _tokenGenerator.HashToken(raw),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                UserId = userId,
            }
        );
        return raw;
    }
}
