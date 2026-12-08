using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Services;
using Xunit;

namespace ExpenseTracker.Api.Tests;

public class ExpenseServiceTests
{
    [Fact]
    public async Task Create_normalizes_and_sets_pending()
    {
        using var t = new TestDb();
        var svc = new ExpenseService(t.Db);
        var dto = await svc.CreateAsync(TestDb.Caller(t.Employee), TestDb.ValidRequest());
        Assert.Equal("Pending", dto.Status);
        Assert.Equal("USD", dto.Currency);
        Assert.Equal("Taxi", dto.Description);
        Assert.Equal("Travel", dto.Category);
    }

    [Theory]
    [InlineData(0, "USD", "Travel", "d", "amount")]
    [InlineData(1.234, "USD", "Travel", "d", "amount")]
    [InlineData(5, "XXX", "Travel", "d", "currency")]
    [InlineData(5, "USD", "Nope", "d", "category")]
    [InlineData(5, "USD", "Travel", "  ", "description")]
    public async Task Create_rejects_invalid_input(double amount, string cur, string cat, string desc, string field)
    {
        using var t = new TestDb();
        var svc = new ExpenseService(t.Db);
        var req = new ExpenseRequest((decimal)amount, cur, cat, DateOnly.FromDateTime(DateTime.UtcNow), desc, null);
        var ex = await Assert.ThrowsAsync<ValidationFailedException>(() => svc.CreateAsync(TestDb.Caller(t.Employee), req));
        Assert.Contains(field, ex.Errors.Keys);
    }

    [Fact]
    public async Task Create_rejects_future_date()
    {
        using var t = new TestDb();
        var svc = new ExpenseService(t.Db);
        var req = TestDb.ValidRequest() with { ExpenseDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(2) };
        var ex = await Assert.ThrowsAsync<ValidationFailedException>(() => svc.CreateAsync(TestDb.Caller(t.Employee), req));
        Assert.Contains("expenseDate", ex.Errors.Keys);
    }

    [Fact]
    public async Task Update_and_delete_blocked_after_decision()
    {
        using var t = new TestDb();
        var svc = new ExpenseService(t.Db);
        var e = t.AddExpense(t.Employee, status: ExpenseStatus.Approved);
        await Assert.ThrowsAsync<ConflictException>(() => svc.UpdateAsync(TestDb.Caller(t.Employee), e.Id, TestDb.ValidRequest()));
        await Assert.ThrowsAsync<ConflictException>(() => svc.DeleteAsync(TestDb.Caller(t.Employee), e.Id));
    }

    [Fact]
    public async Task Other_users_expense_is_not_found()
    {
        using var t = new TestDb();
        var svc = new ExpenseService(t.Db);
        var e = t.AddExpense(t.Employee);
        await Assert.ThrowsAsync<NotFoundException>(() => svc.DeleteAsync(TestDb.Caller(t.Employee2), e.Id));
    }

    [Fact]
    public async Task Pending_expense_can_be_edited_and_deleted()
    {
        using var t = new TestDb();
        var svc = new ExpenseService(t.Db);
        var e = t.AddExpense(t.Employee);
        var updated = await svc.UpdateAsync(TestDb.Caller(t.Employee), e.Id, TestDb.ValidRequest());
        Assert.Equal(25.50m, updated.Amount);
        await svc.DeleteAsync(TestDb.Caller(t.Employee), e.Id);
        Assert.Empty(t.Db.Expenses);
    }

    [Fact]
    public async Task Resubmit_only_allowed_for_own_rejected()
    {
        using var t = new TestDb();
        var svc = new ExpenseService(t.Db);
        var rejected = t.AddExpense(t.Employee, status: ExpenseStatus.Rejected);
        var pending = t.AddExpense(t.Employee);

        var dto = await svc.CreateAsync(TestDb.Caller(t.Employee), TestDb.ValidRequest(rejected.Id));
        Assert.Equal(rejected.Id, dto.ResubmittedFromId);
        Assert.Equal("Pending", dto.Status);

        await Assert.ThrowsAsync<ConflictException>(() => svc.CreateAsync(TestDb.Caller(t.Employee), TestDb.ValidRequest(pending.Id)));
        await Assert.ThrowsAsync<NotFoundException>(() => svc.CreateAsync(TestDb.Caller(t.Employee2), TestDb.ValidRequest(rejected.Id)));
    }

    [Fact]
    public async Task List_returns_only_own_expenses()
    {
        using var t = new TestDb();
        var svc = new ExpenseService(t.Db);
        t.AddExpense(t.Employee);
        t.AddExpense(t.Employee2);
        var list = await svc.ListAsync(TestDb.Caller(t.Employee), null);
        Assert.Single(list);
    }
}
