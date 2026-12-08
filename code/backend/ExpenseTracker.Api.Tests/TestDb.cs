using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Tests;

public sealed class TestDb : IDisposable
{
    public AppDbContext Db { get; }
    public Team Team { get; } = new() { Id = Guid.NewGuid(), Name = "T1" };
    public Team OtherTeam { get; } = new() { Id = Guid.NewGuid(), Name = "T2" };
    public User Manager { get; }
    public User Employee { get; }
    public User Employee2 { get; }
    public User OtherManager { get; }

    public TestDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        Db = new AppDbContext(options);
        Manager = MakeUser("m@x.com", "Manager", Role.Manager, Team.Id);
        Employee = MakeUser("e@x.com", "Employee", Role.Employee, Team.Id);
        Employee2 = MakeUser("e2@x.com", "Employee Two", Role.Employee, Team.Id);
        OtherManager = MakeUser("om@x.com", "Other Manager", Role.Manager, OtherTeam.Id);
        Db.Teams.AddRange(Team, OtherTeam);
        Db.Users.AddRange(Manager, Employee, Employee2, OtherManager);
        Db.SaveChanges();
    }

    private static User MakeUser(string email, string name, Role role, Guid teamId) =>
        new() { Id = Guid.NewGuid(), Email = email, FullName = name, Role = role, TeamId = teamId, PasswordHash = "x" };

    public static CurrentUser Caller(User u) => new(u.Id, u.TeamId, u.Role);

    public Expense AddExpense(User owner, decimal amount = 10m, string currency = "USD",
        ExpenseCategory cat = ExpenseCategory.Meals, ExpenseStatus status = ExpenseStatus.Pending,
        DateOnly? date = null)
    {
        var e = new Expense
        {
            Id = Guid.NewGuid(), UserId = owner.Id, Amount = amount, Currency = currency, Category = cat,
            ExpenseDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow), Description = "desc",
            Status = status, CreatedAt = DateTime.UtcNow
        };
        Db.Expenses.Add(e);
        Db.SaveChanges();
        return e;
    }

    public static ExpenseRequest ValidRequest(Guid? resubmitFrom = null) => new(
        25.50m, "usd", "Travel", DateOnly.FromDateTime(DateTime.UtcNow), "  Taxi  ", resubmitFrom);

    public void Dispose() => Db.Dispose();
}
