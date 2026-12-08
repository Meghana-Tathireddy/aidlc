using System.Globalization;
using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Services;

public class SummaryService(AppDbContext db)
{
    public async Task<MonthlySummaryDto> MonthlyAsync(CurrentUser me, string? month)
    {
        DateOnly first;
        if (string.IsNullOrWhiteSpace(month))
        {
            var today = DateTime.UtcNow;
            first = new DateOnly(today.Year, today.Month, 1);
        }
        else if (DateTime.TryParseExact(month, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            first = new DateOnly(parsed.Year, parsed.Month, 1);
        }
        else
        {
            throw new ValidationFailedException(new Dictionary<string, string[]> { ["month"] = ["Month must be in the format YYYY-MM."] });
        }
        var next = first.AddMonths(1);

        var items = await db.Expenses.AsNoTracking()
            .Where(e => e.UserId == me.UserId && e.ExpenseDate >= first && e.ExpenseDate < next
                        && e.Status != ExpenseStatus.Rejected)
            .Select(e => new { e.Category, e.Currency, e.Status, e.Amount })
            .ToListAsync();

        var rows = items
            .GroupBy(e => new { e.Category, e.Currency })
            .Select(g => new SummaryRowDto(
                g.Key.Category.ToString(),
                g.Key.Currency,
                g.Where(x => x.Status == ExpenseStatus.Approved).Sum(x => x.Amount),
                g.Where(x => x.Status == ExpenseStatus.Pending).Sum(x => x.Amount)))
            .OrderBy(r => r.Currency, StringComparer.Ordinal)
            .ThenBy(r => r.Category, StringComparer.Ordinal)
            .ToList();

        return new MonthlySummaryDto(first.ToString("yyyy-MM", CultureInfo.InvariantCulture), rows);
    }
}
