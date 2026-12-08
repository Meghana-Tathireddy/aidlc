using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Services;

public class ReviewService(AppDbContext db)
{
    public async Task<List<ExpenseDto>> PendingForTeamAsync(CurrentUser me)
    {
        if (!me.IsManager) throw new ForbiddenException();
        var items = await db.Expenses.AsNoTracking()
            .Include(e => e.User).Include(e => e.DecidedBy)
            .Where(e => e.Status == ExpenseStatus.Pending && e.User!.TeamId == me.TeamId && e.UserId != me.UserId)
            .OrderBy(e => e.CreatedAt)
            .ToListAsync();
        return items.Select(ExpenseDto.From).ToList();
    }

    public Task<ExpenseDto> ApproveAsync(CurrentUser me, Guid id, string? comment) =>
        DecideAsync(me, id, ExpenseStatus.Approved, comment);

    public Task<ExpenseDto> RejectAsync(CurrentUser me, Guid id, string? comment) =>
        DecideAsync(me, id, ExpenseStatus.Rejected, comment);

    private async Task<ExpenseDto> DecideAsync(CurrentUser me, Guid id, ExpenseStatus decision, string? comment)
    {
        if (!me.IsManager) throw new ForbiddenException();

        var expense = await db.Expenses.Include(e => e.User).FirstOrDefaultAsync(e => e.Id == id);
        if (expense is null || expense.User!.TeamId != me.TeamId) throw new NotFoundException();
        if (expense.UserId == me.UserId) throw new ForbiddenException("You cannot decide your own expense.");

        var trimmed = comment?.Trim();
        if (decision == ExpenseStatus.Rejected && string.IsNullOrEmpty(trimmed))
            throw new ValidationFailedException(new Dictionary<string, string[]> { ["comment"] = ["A comment is required when rejecting."] });
        if (trimmed is { Length: > 1000 })
            throw new ValidationFailedException(new Dictionary<string, string[]> { ["comment"] = ["Comment must be 1000 characters or fewer."] });

        // Last decision wins (BR15): no concurrency token.
        expense.Status = decision;
        expense.DecidedByUserId = me.UserId;
        expense.DecidedAt = DateTime.UtcNow;
        expense.DecisionComment = string.IsNullOrEmpty(trimmed) ? null : trimmed;
        await db.SaveChangesAsync();

        var reloaded = await db.Expenses.AsNoTracking().Include(e => e.User).Include(e => e.DecidedBy).FirstAsync(e => e.Id == id);
        return ExpenseDto.From(reloaded);
    }
}
