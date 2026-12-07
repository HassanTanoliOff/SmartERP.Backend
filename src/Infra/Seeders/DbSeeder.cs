using Application.Interfaces;
using Core.Entities;
using Core.Enums;
using Infra.DBContext;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Infra.Seeders;

public static class DbSeeder
{
    public static async Task SeedAdminAsync(
        AppDbContext dbContext,
        IPasswordHasher<User> hasher,
        IConfiguration config
    )
    {
        if (await dbContext.Users.AnyAsync(x => x.Role == UserRoles.SuperAdmin))
            return;

        var superAdmin = new User
        {
            Name = config["SeedAdmin:UserName"]!,
            Email = config["SeedAdmin:Email"]!,
            Role = UserRoles.SuperAdmin,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        superAdmin.PasswordHash = hasher.HashPassword(superAdmin, config["SeedAdmin:Password"]!);

        dbContext.Users.Add(superAdmin);
        await dbContext.SaveChangesAsync();
    }
}
