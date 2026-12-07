using Application.DTOs;
using Application.Helpers;
using Application.Interfaces;
using Core.Entities;
using FluentValidation;

namespace Application.Services;

public class AuthService : IAuthService
{
    private readonly ITokenGenerator _tokenGenerator;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IValidator<LoginRequest> _loginValidator;
    private readonly IValidator<RefreshRequest> _refreshValidator;

    public AuthService(
        ITokenGenerator tokenGenerator,
        IRefreshTokenRepository refreshTokenRepository,
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IValidator<LoginRequest> loginValidator,
        IValidator<RefreshRequest> refreshValidator
    )
    {
        _tokenGenerator = tokenGenerator;
        _refreshTokenRepository = refreshTokenRepository;
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _loginValidator = loginValidator;
        _refreshValidator = refreshValidator;
    }

    public async Task<TokenResponse> LoginAsync(LoginRequest request)
    {
        RequestNormalizer.Normalize(request);

        var loginResult = await _loginValidator.ValidateAsync(request);
        if (!loginResult.IsValid)
        {
            throw new ArgumentException(
                string.Join("; ", loginResult.Errors.Select(e => e.ErrorMessage))
            );
        }

        var email = request.Email;
        var password = request.Password;

        var user = await _userRepository.GetByEmailAsync(email);
        if (user is null)
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException("Account is disabled.");
        }

        if (user.LockoutEndDate.HasValue && user.LockoutEndDate > DateTime.UtcNow)
        {
            throw new UnauthorizedAccessException($"Account locked until {user.LockoutEndDate:u}.");
        }

        if (!_passwordHasher.VerifyHash(password, user.PasswordHash))
        {
            user.FailedLoginCount++;
            if (user.FailedLoginCount >= 5)
            {
                user.LockoutEndDate = DateTime.UtcNow.AddMinutes(15);
            }
            await _userRepository.SaveChangesAsync();
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        user.FailedLoginCount = 0;
        user.LockoutEndDate = null;
        user.UpdatedAt = DateTime.UtcNow;
        await _userRepository.SaveChangesAsync();

        return await CreateTokensAsync(user.Id, user.Role.ToString());
    }

    public async Task<TokenResponse?> RefreshAsync(RefreshRequest request)
    {
        RequestNormalizer.Normalize(request);

        var refreshResult = await _refreshValidator.ValidateAsync(request);
        if (!refreshResult.IsValid)
        {
            throw new ArgumentException(
                string.Join("; ", refreshResult.Errors.Select(e => e.ErrorMessage))
            );
        }

        var token = request.RefreshToken;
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
