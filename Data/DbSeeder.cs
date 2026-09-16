using Microsoft.EntityFrameworkCore;
using ResAPI.Models;

namespace ResAPI.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.MigrateAsync();
        await SeedAdminAsync(context);
    }

    private static async Task SeedAdminAsync(AppDbContext context)
    {
        var exists = await context.Users.AnyAsync(u => u.Role == UserRole.Admin);

        if (exists)
        {
            return;
        }

        var admin = new User
        {
            Username = "developer",
            FullName = "Nhletelo Bethel",
            PhoneNumber = "0842059181",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = UserRole.Admin,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}