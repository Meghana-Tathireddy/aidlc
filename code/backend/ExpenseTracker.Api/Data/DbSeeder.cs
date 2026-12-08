using ExpenseTracker.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Data;

/// <summary>Seeds a demo team and users. Only invoked in the Development environment.</summary>
public static class DbSeeder
{
    public const string DemoPassword = "Passw0rd!demo";

    public static async Task SeedAsync(AppDbContext db, IPasswordHasher<User> hasher)
    {
        if (await db.Users.AnyAsync()) return;

        var team = new Team { Name = "Engineering" };
        db.Teams.Add(team);

        User Make(string email, string name, UserRole role)
        {
            var u = new User { Email = email, FullName = name, Role = role, TeamId = team.Id };
            u.PasswordHash = hasher.HashPassword(u, DemoPassword);
            return u;
        }

        db.Users.AddRange(
            Make("manager@example.com", "Morgan Manager", UserRole.Manager),
            Make("alice@example.com", "Alice Employee", UserRole.Employee),
            Make("bob@example.com", "Bob Employee", UserRole.Employee));

        await db.SaveChangesAsync();
    }
}
