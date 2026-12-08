using ExpenseTracker.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Data;

/// <summary>Development-only demo data. Never run in Production.</summary>
public static class DbSeeder
{
    public const string DemoPassword = "Password123!";

    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Teams.AnyAsync()) return;

        var hasher = new PasswordHasher<User>();
        var team = new Team { Id = Guid.NewGuid(), Name = "Demo Team" };
        db.Teams.Add(team);

        User Make(string email, string name, Role role)
        {
            var u = new User { Id = Guid.NewGuid(), Email = email, FullName = name, Role = role, TeamId = team.Id };
            u.PasswordHash = hasher.HashPassword(u, DemoPassword);
            return u;
        }

        var manager = Make("manager@example.com", "Morgan Manager", Role.Manager);
        var alice = Make("alice@example.com", "Alice Employee", Role.Employee);
        var bob = Make("bob@example.com", "Bob Employee", Role.Employee);
        db.Users.AddRange(manager, alice, bob);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        Expense E(User owner, decimal amount, string cur, ExpenseCategory cat, int daysAgo, string desc) => new()
        {
            Id = Guid.NewGuid(), UserId = owner.Id, Amount = amount, Currency = cur, Category = cat,
            ExpenseDate = today.AddDays(-daysAgo), Description = desc, Status = ExpenseStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        var approved = E(alice, 120.50m, "USD", ExpenseCategory.Travel, 6, "Airport taxi");
        approved.Status = ExpenseStatus.Approved;
        approved.DecidedByUserId = manager.Id;
        approved.DecidedAt = DateTime.UtcNow;
        approved.DecisionComment = "Approved, thanks.";

        var rejected = E(alice, 45m, "EUR", ExpenseCategory.Meals, 4, "Team lunch");
        rejected.Status = ExpenseStatus.Rejected;
        rejected.DecidedByUserId = manager.Id;
        rejected.DecidedAt = DateTime.UtcNow;
        rejected.DecisionComment = "Please attach the correct receipt details and resubmit.";

        db.Expenses.AddRange(
            approved, rejected,
            E(alice, 299.99m, "USD", ExpenseCategory.Software, 2, "Annual design tool licence"),
            E(bob, 80m, "USD", ExpenseCategory.OfficeSupplies, 1, "Notebooks and pens"),
            E(bob, 560m, "GBP", ExpenseCategory.Accommodation, 3, "Hotel for client visit"));

        await db.SaveChangesAsync();
    }
}
