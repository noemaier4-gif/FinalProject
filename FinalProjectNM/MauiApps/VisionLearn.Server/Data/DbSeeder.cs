using Microsoft.EntityFrameworkCore;
using VisionLearn.Server.Models;
using VisionLearn.Server.Services;

namespace VisionLearn.Server.Data;

public static class DbSeeder
{
    public const string DemoUsername = "demo";
    public const string DemoPassword = "Demo1234";

    public static async Task SeedAsync(AppDbContext db, IPasswordHasher hasher)
    {
        if (await db.Users.AnyAsync(u => u.Username == DemoUsername))
        {
            return;
        }

        var (hash, salt) = hasher.Hash(DemoPassword);
        db.Users.Add(new User
        {
            Username = DemoUsername,
            PasswordHash = hash,
            PasswordSalt = salt
        });
        await db.SaveChangesAsync();
    }
}
