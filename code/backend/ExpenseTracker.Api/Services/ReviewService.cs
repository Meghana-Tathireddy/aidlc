using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Services;

public class ReviewService(AppDbContext db)
{
    public async Task<List<ExpenseDto>> PendingForTeamAsync(CurrentUser manager)
    {
        RequireManager(manager);
        var items = await db.Expenses.AsNoTracking()
            .Include(e => e.User)
            .Where(e => e.Status == ExpenseStatus.Pending && e.User!.TeamId == manager.TeamId && e.UserId != manager.Id)
            .OrderBy(e => e.CreatedAt)
            .ToListAsync();
        return items.Select(ExpenseMapping.ToDto).ToList();
    }

    public async Task<ExpenseDto> DecideAsync(CurrentUser manager, Guid id, bool approve, string? comment)
    {
        RequireManager(manager);

        var expense = await db.Expenses.Include(e => e.User).FirstOrDefaultAsync(e => e.Id == id);
        if (expense is null || expense.User!.TeamId != manager.TeamId)
            throw new NotFoundException("Expense not found.");
        if (expense.UserId == manager.Id)
            throw new ForbiddenException("You cannot decide your own expense.");

        var trimmed = comment?.Trim();
        if (!approve && string.IsNullOrEmpty(trimmed))
            throw new ValidationFailedException("comment", "A comment is required when rejecting an expense.");
        if (trimmed is { Length: > 1000 })
            throw new ValidationFailedException("comment", "Comment must be 1000 characters or fewer.");

        expense.Status = approve ? ExpenseStatus.Approved : ExpenseStatus.Rejected;
        expense.DecidedByUserId = manager.Id;
        expense.DecidedAt = DateTime.UtcNow;
        expense.DecisionComment = string.IsNullOrEmpty(trimmed) ? null : trimmed;
        await db.SaveChangesAsync();

        expense.DecidedBy = await db.Users.AsNoTracking().FirstAsync(u => u.Id == manager.Id);
        return ExpenseMapping.ToDto(expense);
    }

    private static void RequireManager(CurrentUser user)
    {
        if (!user.IsManager) throw new ForbiddenException("Only managers can review expenses.");
    }
}
