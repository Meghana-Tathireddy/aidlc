using ExpenseTracker.Api.Services;
using Xunit;

namespace ExpenseTracker.Api.Tests;

public class SummaryServiceTests
{
    private readonly TestDb t = new();
    private SummaryService Svc => new(t.Db);

    private static DateOnly D(int y, int m, int d) => new(y, m, d);

    [Fact]
    public async Task Groups_by_category_and_currency_with_separate_status_totals()
    {
        var past = D(2023, 5, 10);
        var a = await t.Submit(t.Alice, TestDb.Request(10m, "USD", "Meals", past));
        await t.Submit(t.Alice, TestDb.Request(5m, "USD", "Meals", past));
        await t.Submit(t.Alice, TestDb.Request(7m, "EUR", "Meals", past));
        var rejected = await t.Submit(t.Alice, TestDb.Request(99m, "USD", "Meals", past));
        var review = new ReviewService(t.Db);
        await review.ApproveAsync(TestDb.As(t.Manager), a.Id, null);
        await review.RejectAsync(TestDb.As(t.Manager), rejected.Id, "no");

        var res = await Svc.MonthlyAsync(TestDb.As(t.Alice), "2023-05");

        Assert.Equal("2023-05", res.Month);
        Assert.Equal(2, res.Rows.Count);
        var eur = res.Rows[0];
        Assert.Equal(("Meals", "EUR", 0m, 7m), (eur.Category, eur.Currency, eur.ApprovedTotal, eur.PendingTotal));
        var usd = res.Rows[1];
        Assert.Equal(("Meals", "USD", 10m, 5m), (usd.Category, usd.Currency, usd.ApprovedTotal, usd.PendingTotal));
    }

    [Fact]
    public async Task Excludes_other_months_and_other_users()
    {
        await t.Submit(t.Alice, TestDb.Request(10m, "USD", "Travel", D(2023, 5, 31)));
        await t.Submit(t.Alice, TestDb.Request(20m, "USD", "Travel", D(2023, 6, 1)));
        await t.Submit(t.Bob, TestDb.Request(30m, "USD", "Travel", D(2023, 5, 15)));
        var res = await Svc.MonthlyAsync(TestDb.As(t.Alice), "2023-05");
        Assert.Single(res.Rows);
        Assert.Equal(10m, res.Rows[0].PendingTotal);
    }

    [Fact]
    public async Task Invalid_month_is_rejected_and_default_is_current_month()
    {
        await Assert.ThrowsAsync<ValidationFailedException>(() => Svc.MonthlyAsync(TestDb.As(t.Alice), "2023-13"));
        var res = await Svc.MonthlyAsync(TestDb.As(t.Alice), null);
        Assert.Equal(DateTime.UtcNow.ToString("yyyy-MM"), res.Month);
    }
}
