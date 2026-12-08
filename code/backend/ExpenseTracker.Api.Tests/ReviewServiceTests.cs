using ExpenseTracker.Api.Services;
using Xunit;

namespace ExpenseTracker.Api.Tests;

public class ReviewServiceTests
{
    private readonly TestDb t = new();
    private ReviewService Svc => new(t.Db);

    [Fact]
    public async Task Pending_lists_only_team_members_excluding_manager_own()
    {
        await t.Submit(t.Alice);
        await t.Submit(t.Bob);
        await t.Submit(t.Manager);
        await t.Submit(t.OtherEmployee);
        var list = await Svc.PendingForTeamAsync(TestDb.As(t.Manager));
        Assert.Equal(2, list.Count);
        Assert.All(list, e => Assert.NotEqual(t.OtherEmployee.Id, e.OwnerId));
        Assert.All(list, e => Assert.NotEqual(t.Manager.Id, e.OwnerId));
    }

    [Fact]
    public async Task Employee_cannot_list_or_decide()
    {
        var dto = await t.Submit(t.Alice);
        await Assert.ThrowsAsync<ForbiddenException>(() => Svc.PendingForTeamAsync(TestDb.As(t.Bob)));
        await Assert.ThrowsAsync<ForbiddenException>(() => Svc.ApproveAsync(TestDb.As(t.Bob), dto.Id, null));
    }

    [Fact]
    public async Task Approve_records_decider_and_optional_comment()
    {
        var dto = await t.Submit(t.Alice);
        var res = await Svc.ApproveAsync(TestDb.As(t.Manager), dto.Id, " ok ");
        Assert.Equal("Approved", res.Status);
        Assert.Equal("ok", res.DecisionComment);
        Assert.Equal("manager", res.DecidedByName);
        Assert.NotNull(res.DecidedAt);
    }

    [Fact]
    public async Task Reject_requires_comment()
    {
        var dto = await t.Submit(t.Alice);
        var ex = await Assert.ThrowsAsync<ValidationFailedException>(() => Svc.RejectAsync(TestDb.As(t.Manager), dto.Id, "  "));
        Assert.Contains("comment", ex.Errors.Keys);
        var res = await Svc.RejectAsync(TestDb.As(t.Manager), dto.Id, "Missing receipt");
        Assert.Equal("Rejected", res.Status);
    }

    [Fact]
    public async Task Manager_cannot_decide_own_expense()
    {
        var dto = await t.Submit(t.Manager);
        await Assert.ThrowsAsync<ForbiddenException>(() => Svc.ApproveAsync(TestDb.As(t.Manager), dto.Id, null));
    }

    [Fact]
    public async Task Manager_cannot_decide_other_team_expense()
    {
        var dto = await t.Submit(t.OtherEmployee);
        await Assert.ThrowsAsync<NotFoundException>(() => Svc.ApproveAsync(TestDb.As(t.Manager), dto.Id, null));
    }

    [Fact]
    public async Task Other_manager_of_same_team_may_decide_managers_expense()
    {
        var dto = await t.Submit(t.Manager);
        var res = await Svc.ApproveAsync(TestDb.As(t.Manager2), dto.Id, null);
        Assert.Equal("Approved", res.Status);
    }

    [Fact]
    public async Task Last_decision_wins()
    {
        var dto = await t.Submit(t.Alice);
        await Svc.ApproveAsync(TestDb.As(t.Manager), dto.Id, null);
        var res = await Svc.RejectAsync(TestDb.As(t.Manager2), dto.Id, "Changed mind");
        Assert.Equal("Rejected", res.Status);
        Assert.Equal("manager2", res.DecidedByName);
    }
}
