using Application.DTOs;
using Application.Exceptions;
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
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(
        ITokenGenerator tokenGenerator,
        IRefreshTokenRepository refreshTokenRepository,
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IValidator<LoginRequest> loginValidator,
        IValidator<RefreshRequest> refreshValidator,
        IUnitOfWork unitOfWork
    )
    {
        _tokenGenerator = tokenGenerator;
        _refreshTokenRepository = refreshTokenRepository;
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _loginValidator = loginValidator;
        _refreshValidator = refreshValidator;
        _unitOfWork = unitOfWork;
    }

    public async Task<TokenResponse> LoginAsync(LoginRequest request)
    {
        RequestNormalizer.Normalize(request);

        await ValidationHelper.ValidateAndThrowAsync(_loginValidator, request);

        var email = request.Email;
        var password = request.Password;

        var user = await _userRepository.GetByEmailAsync(email);
        if (user is null)
        {
            // Do not return Unauthorized() here because the Application layer must not
            // depend on ASP.NET Core or any HTTP-specific type.
            throw new InvalidCredentialsException();
        }

        if (!user.IsActive)
        {
            throw new InvalidCredentialsException("Account is disabled.");
        }

        if (user.LockoutEndDate.HasValue && user.LockoutEndDate > DateTime.UtcNow)
        {
            throw new InvalidCredentialsException($"Account locked until {user.LockoutEndDate:u}");
        }

        if (!_passwordHasher.VerifyHash(password, user.PasswordHash))
        {
            user.FailedLoginCount++;
            if (user.FailedLoginCount >= 5)
            {
                user.LockoutEndDate = DateTime.UtcNow.AddMinutes(15);
            }
            await _unitOfWork.SaveChangesAsync();
            throw new InvalidCredentialsException();
        }

        user.FailedLoginCount = 0;
        user.LockoutEndDate = null;
        user.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();
        return await CreateTokensAsync(user.Id, user.Role.ToString());
    }

    public async Task<TokenResponse> RefreshAsync(RefreshRequest request)
    {
        RequestNormalizer.Normalize(request);
        await ValidationHelper.ValidateAndThrowAsync(_refreshValidator, request);

        var token = request.RefreshToken;
        var tokenHash = _tokenGenerator.HashToken(token);
        var oldToken = await _refreshTokenRepository.GetActiveByHashAsync(tokenHash);
        if (oldToken is null)
            // A missing or expired refresh token is an authentication failure, not a
            // normal null result for the controller to format itself.
            throw new InvalidCredentialsException("Invalid or expired refresh token.");
        oldToken.RevokedAt = DateTime.UtcNow;
        var newRaw = await AddRefreshTokenAsync(oldToken.UserId);
        await _refreshTokenRepository.SaveChangesAsync();

        return new TokenResponse
        {
            AccessToken = _tokenGenerator.CreateAccessToken(
                oldToken.UserId,
                oldToken.User.Role.ToString()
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
