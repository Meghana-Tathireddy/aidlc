using System.Globalization;
using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Services;

public class SummaryService(AppDbContext db)
{
    public async Task<SummaryDto> MonthlyAsync(CurrentUser user, string? month)
    {
        DateOnly first;
        if (string.IsNullOrWhiteSpace(month))
        {
            var today = DateTime.UtcNow;
            first = new DateOnly(today.Year, today.Month, 1);
        }
        else if (!DateTime.TryParseExact(month, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            throw new ValidationFailedException("month", "Month must be in the format YYYY-MM.");
        }
        else
        {
            first = new DateOnly(parsed.Year, parsed.Month, 1);
        }
        var next = first.AddMonths(1);

        var expenses = await db.Expenses.AsNoTracking()
            .Where(e => e.UserId == user.Id && e.ExpenseDate >= first && e.ExpenseDate < next
                        && e.Status != ExpenseStatus.Rejected)
            .ToListAsync();

        var rows = expenses
            .GroupBy(e => new { e.Category, e.Currency })
            .Select(g => new SummaryRowDto(
                g.Key.Category.ToString(), g.Key.Currency,
                g.Where(e => e.Status == ExpenseStatus.Approved).Sum(e => e.Amount),
                g.Where(e => e.Status == ExpenseStatus.Pending).Sum(e => e.Amount)))
            .OrderBy(r => r.Currency, StringComparer.Ordinal)
            .ThenBy(r => r.Category, StringComparer.Ordinal)
            .ToList();

        return new SummaryDto(first.ToString("yyyy-MM", CultureInfo.InvariantCulture), rows);
    }
}
