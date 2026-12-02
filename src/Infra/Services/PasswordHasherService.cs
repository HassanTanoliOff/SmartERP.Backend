using Application.Interfaces;
using Core.Entities;
using Microsoft.AspNetCore.Identity;

namespace Infra.Services;

public class PasswordHasherService : IPasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    public string HashPassword(string password)
    {
        return _hasher.HashPassword(new User(), password);
    }

    public bool VerifyHash(string password, string hash)
    {
        var result = _hasher.VerifyHashedPassword(new User(), hash, password);
        return result == PasswordVerificationResult.Success;
    }
}
