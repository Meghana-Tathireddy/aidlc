using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Tests;

public class TestDb
{
    public AppDbContext Db { get; }
    public Team Team { get; } = new() { Name = "Eng" };
    public Team OtherTeam { get; } = new() { Name = "Sales" };
    public User Alice { get; }
    public User Bob { get; }
    public User Manager { get; }
    public User Manager2 { get; }
    public User OtherEmployee { get; }
    public User OtherManager { get; }

    public TestDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        Db = new AppDbContext(options);

        User Make(string name, UserRole role, Team team) =>
            new() { Email = $"{name}@x.com", FullName = name, Role = role, TeamId = team.Id, PasswordHash = "x" };

        Alice = Make("alice", UserRole.Employee, Team);
        Bob = Make("bob", UserRole.Employee, Team);
        Manager = Make("manager", UserRole.Manager, Team);
        Manager2 = Make("manager2", UserRole.Manager, Team);
        OtherEmployee = Make("other", UserRole.Employee, OtherTeam);
        OtherManager = Make("othermgr", UserRole.Manager, OtherTeam);
        Db.Teams.AddRange(Team, OtherTeam);
        Db.Users.AddRange(Alice, Bob, Manager, Manager2, OtherEmployee, OtherManager);
        Db.SaveChanges();
    }

    public static CurrentUser As(User u) => new(u.Id, u.TeamId, u.Role);

    public static ExpenseRequest Request(
        decimal amount = 10m, string currency = "USD", string category = "Meals",
        DateOnly? date = null, string description = "Lunch", Guid? resubmitted = null) =>
        new(amount, currency, category, date ?? DateOnly.FromDateTime(DateTime.UtcNow), description, resubmitted);

    public async Task<ExpenseDto> Submit(User u, ExpenseRequest? req = null) =>
        await new ExpenseService(Db).CreateAsync(As(u), req ?? Request());
}
