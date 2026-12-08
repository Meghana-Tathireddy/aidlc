using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Services;
using Xunit;

namespace ExpenseTracker.Api.Tests;

public class SummaryServiceTests
{
    [Fact]
    public async Task Groups_by_category_and_currency_without_conversion()
    {
        using var t = new TestDb();
        var svc = new SummaryService(t.Db);
        var d = new DateOnly(2024, 3, 10);
        t.AddExpense(t.Employee, 10m, "USD", ExpenseCategory.Meals, ExpenseStatus.Approved, d);
        t.AddExpense(t.Employee, 5.5m, "USD", ExpenseCategory.Meals, ExpenseStatus.Approved, d);
        t.AddExpense(t.Employee, 7m, "USD", ExpenseCategory.Meals, ExpenseStatus.Pending, d);
        t.AddExpense(t.Employee, 100m, "EUR", ExpenseCategory.Meals, ExpenseStatus.Approved, d);
        t.AddExpense(t.Employee, 50m, "USD", ExpenseCategory.Travel, ExpenseStatus.Rejected, d);

        var s = await svc.MonthlyAsync(TestDb.Caller(t.Employee), "2024-03");
        Assert.Equal("2024-03", s.Month);
        Assert.Equal(2, s.Rows.Count);
        var eur = s.Rows[0];
        Assert.Equal(("Meals", "EUR", 100m, 0m), (eur.Category, eur.Currency, eur.ApprovedTotal, eur.PendingTotal));
        var usd = s.Rows[1];
        Assert.Equal(("Meals", "USD", 15.5m, 7m), (usd.Category, usd.Currency, usd.ApprovedTotal, usd.PendingTotal));
    }

    [Fact]
    public async Task Excludes_other_months_and_other_users()
    {
        using var t = new TestDb();
        var svc = new SummaryService(t.Db);
        t.AddExpense(t.Employee, 10m, "USD", ExpenseCategory.Meals, ExpenseStatus.Approved, new DateOnly(2024, 2, 29));
        t.AddExpense(t.Employee, 10m, "USD", ExpenseCategory.Meals, ExpenseStatus.Approved, new DateOnly(2024, 4, 1));
        t.AddExpense(t.Employee2, 10m, "USD", ExpenseCategory.Meals, ExpenseStatus.Approved, new DateOnly(2024, 3, 15));
        var s = await svc.MonthlyAsync(TestDb.Caller(t.Employee), "2024-03");
        Assert.Empty(s.Rows);
    }

    [Fact]
    public async Task Invalid_month_is_rejected_and_default_is_current()
    {
        using var t = new TestDb();
        var svc = new SummaryService(t.Db);
        await Assert.ThrowsAsync<ValidationFailedException>(() => svc.MonthlyAsync(TestDb.Caller(t.Employee), "2024-13"));
        var s = await svc.MonthlyAsync(TestDb.Caller(t.Employee), null);
        Assert.Equal(DateTime.UtcNow.ToString("yyyy-MM"), s.Month);
    }
}
