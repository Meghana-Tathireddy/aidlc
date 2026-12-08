using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Services;
using Xunit;

namespace ExpenseTracker.Api.Tests;

public class ExpenseServiceTests
{
    private readonly TestDb t = new();
    private ExpenseService Svc => new(t.Db);

    [Fact]
    public async Task Create_sets_pending_and_normalizes_currency()
    {
        var dto = await t.Submit(t.Alice, TestDb.Request(currency: "usd", description: "  Taxi  "));
        Assert.Equal("Pending", dto.Status);
        Assert.Equal("USD", dto.Currency);
        Assert.Equal("Taxi", dto.Description);
        Assert.Equal(t.Alice.Id, dto.OwnerId);
    }

    [Theory]
    [InlineData(0, "USD", "Meals", "Lunch", "amount")]
    [InlineData(-5, "USD", "Meals", "Lunch", "amount")]
    [InlineData(1.234, "USD", "Meals", "Lunch", "amount")]
    [InlineData(5, "XXX", "Meals", "Lunch", "currency")]
    [InlineData(5, "USD", "Bogus", "Lunch", "category")]
    [InlineData(5, "USD", "Meals", "   ", "description")]
    public async Task Create_rejects_invalid_input(double amount, string cur, string cat, string desc, string field)
    {
        var ex = await Assert.ThrowsAsync<ValidationFailedException>(() =>
            Svc.CreateAsync(TestDb.As(t.Alice), TestDb.Request((decimal)amount, cur, cat, null, desc)));
        Assert.Contains(field, ex.Errors.Keys);
    }

    [Fact]
    public async Task Create_rejects_future_date()
    {
        var future = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(2);
        var ex = await Assert.ThrowsAsync<ValidationFailedException>(() =>
            Svc.CreateAsync(TestDb.As(t.Alice), TestDb.Request(date: future)));
        Assert.Contains("expenseDate", ex.Errors.Keys);
    }

    [Fact]
    public async Task List_returns_only_own_expenses()
    {
        await t.Submit(t.Alice);
        await t.Submit(t.Bob);
        var list = await Svc.ListAsync(TestDb.As(t.Alice));
        Assert.Single(list);
    }

    [Fact]
    public async Task Update_pending_works_and_other_user_gets_404()
    {
        var dto = await t.Submit(t.Alice);
        var updated = await Svc.UpdateAsync(TestDb.As(t.Alice), dto.Id, TestDb.Request(25m, "EUR"));
        Assert.Equal(25m, updated.Amount);
        Assert.Equal("EUR", updated.Currency);
        await Assert.ThrowsAsync<NotFoundException>(() => Svc.UpdateAsync(TestDb.As(t.Bob), dto.Id, TestDb.Request()));
    }

    [Fact]
    public async Task Decided_expense_cannot_be_edited_or_deleted()
    {
        var dto = await t.Submit(t.Alice);
        await new ReviewService(t.Db).ApproveAsync(TestDb.As(t.Manager), dto.Id, null);
        await Assert.ThrowsAsync<ConflictException>(() => Svc.UpdateAsync(TestDb.As(t.Alice), dto.Id, TestDb.Request()));
        await Assert.ThrowsAsync<ConflictException>(() => Svc.DeleteAsync(TestDb.As(t.Alice), dto.Id));
    }

    [Fact]
    public async Task Delete_pending_removes_expense()
    {
        var dto = await t.Submit(t.Alice);
        await Svc.DeleteAsync(TestDb.As(t.Alice), dto.Id);
        Assert.Empty(await Svc.ListAsync(TestDb.As(t.Alice)));
    }

    [Fact]
    public async Task Resubmit_requires_own_rejected_expense()
    {
        var pending = await t.Submit(t.Alice);
        await Assert.ThrowsAsync<ConflictException>(() =>
            Svc.CreateAsync(TestDb.As(t.Alice), TestDb.Request(resubmitted: pending.Id)));

        await new ReviewService(t.Db).RejectAsync(TestDb.As(t.Manager), pending.Id, "No receipt");
        var again = await Svc.CreateAsync(TestDb.As(t.Alice), TestDb.Request(resubmitted: pending.Id));
        Assert.Equal("Pending", again.Status);
        Assert.Equal(pending.Id, again.ResubmittedFromId);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            Svc.CreateAsync(TestDb.As(t.Bob), TestDb.Request(resubmitted: pending.Id)));
    }
}
