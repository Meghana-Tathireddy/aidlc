using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Services;
using Xunit;

namespace ExpenseTracker.Api.Tests;

public class ReviewServiceTests
{
    [Fact]
    public async Task Pending_lists_only_team_members_excluding_self()
    {
        using var t = new TestDb();
        var svc = new ReviewService(t.Db);
        var mine = t.AddExpense(t.Employee);
        t.AddExpense(t.Manager);
        t.AddExpense(t.OtherManager);
        t.AddExpense(t.Employee2, status: ExpenseStatus.Approved);

        var list = await svc.PendingForTeamAsync(TestDb.Caller(t.Manager));
        Assert.Equal(mine.Id, Assert.Single(list).Id);
    }

    [Fact]
    public async Task Employee_cannot_review()
    {
        using var t = new TestDb();
        var svc = new ReviewService(t.Db);
        await Assert.ThrowsAsync<ForbiddenException>(() => svc.PendingForTeamAsync(TestDb.Caller(t.Employee)));
        var e = t.AddExpense(t.Employee2);
        await Assert.ThrowsAsync<ForbiddenException>(() => svc.DecideAsync(TestDb.Caller(t.Employee), e.Id, true, null));
    }

    [Fact]
    public async Task Approve_records_decision_and_allows_empty_comment()
    {
        using var t = new TestDb();
        var svc = new ReviewService(t.Db);
        var e = t.AddExpense(t.Employee);
        var dto = await svc.DecideAsync(TestDb.Caller(t.Manager), e.Id, true, null);
        Assert.Equal("Approved", dto.Status);
        Assert.Equal("Manager", dto.DecidedByName);
        Assert.NotNull(dto.DecidedAt);
    }

    [Fact]
    public async Task Reject_requires_comment()
    {
        using var t = new TestDb();
        var svc = new ReviewService(t.Db);
        var e = t.AddExpense(t.Employee);
        var ex = await Assert.ThrowsAsync<ValidationFailedException>(() => svc.DecideAsync(TestDb.Caller(t.Manager), e.Id, false, "  "));
        Assert.Contains("comment", ex.Errors.Keys);

        var dto = await svc.DecideAsync(TestDb.Caller(t.Manager), e.Id, false, " Missing receipt ");
        Assert.Equal("Rejected", dto.Status);
        Assert.Equal("Missing receipt", dto.DecisionComment);
    }

    [Fact]
    public async Task Manager_cannot_decide_own_or_other_team_expense()
    {
        using var t = new TestDb();
        var svc = new ReviewService(t.Db);
        var own = t.AddExpense(t.Manager);
        await Assert.ThrowsAsync<ForbiddenException>(() => svc.DecideAsync(TestDb.Caller(t.Manager), own.Id, true, null));

        var foreign = t.AddExpense(t.OtherManager);
        await Assert.ThrowsAsync<NotFoundException>(() => svc.DecideAsync(TestDb.Caller(t.Manager), foreign.Id, true, null));
    }
}
