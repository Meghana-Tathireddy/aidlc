using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Services;

public class ExpenseService(AppDbContext db)
{
    public async Task<List<ExpenseDto>> ListAsync(CurrentUser user, string? status)
    {
        var query = db.Expenses.AsNoTracking()
            .Include(e => e.User).Include(e => e.DecidedBy)
            .Where(e => e.UserId == user.Id);

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!EnumParsing.TryParseName<ExpenseStatus>(status, out var s))
                throw new ValidationFailedException("status", "Unknown status.");
            query = query.Where(e => e.Status == s);
        }

        var items = await query.OrderByDescending(e => e.ExpenseDate).ThenByDescending(e => e.CreatedAt).ToListAsync();
        return items.Select(ExpenseMapping.ToDto).ToList();
    }

    public async Task<ExpenseDto> CreateAsync(CurrentUser user, ExpenseRequest req)
    {
        var parsed = Validate(req);

        if (req.ResubmittedFromId is { } fromId)
        {
            var source = await db.Expenses.AsNoTracking().FirstOrDefaultAsync(e => e.Id == fromId && e.UserId == user.Id)
                ?? throw new NotFoundException("The expense to resubmit was not found.");
            if (source.Status != ExpenseStatus.Rejected)
                throw new ConflictException("Only rejected expenses can be resubmitted.");
        }

        var expense = new Expense
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Amount = req.Amount,
            Currency = parsed.Currency,
            Category = parsed.Category,
            ExpenseDate = req.ExpenseDate,
            Description = parsed.Description,
            Status = ExpenseStatus.Pending,
            ResubmittedFromId = req.ResubmittedFromId,
            CreatedAt = DateTime.UtcNow
        };
        db.Expenses.Add(expense);
        await db.SaveChangesAsync();

        expense.User = await db.Users.AsNoTracking().FirstAsync(u => u.Id == user.Id);
        return ExpenseMapping.ToDto(expense);
    }

    public async Task<ExpenseDto> UpdateAsync(CurrentUser user, Guid id, ExpenseRequest req)
    {
        var expense = await LoadOwnPendingAsync(user, id);
        var parsed = Validate(req);

        expense.Amount = req.Amount;
        expense.Currency = parsed.Currency;
        expense.Category = parsed.Category;
        expense.ExpenseDate = req.ExpenseDate;
        expense.Description = parsed.Description;
        await db.SaveChangesAsync();
        return ExpenseMapping.ToDto(expense);
    }

    public async Task DeleteAsync(CurrentUser user, Guid id)
    {
        var expense = await LoadOwnPendingAsync(user, id);
        db.Expenses.Remove(expense);
        await db.SaveChangesAsync();
    }

    private async Task<Expense> LoadOwnPendingAsync(CurrentUser user, Guid id)
    {
        var expense = await db.Expenses.Include(e => e.User).FirstOrDefaultAsync(e => e.Id == id && e.UserId == user.Id)
            ?? throw new NotFoundException("Expense not found.");
        if (expense.Status != ExpenseStatus.Pending)
            throw new ConflictException("Only pending expenses can be edited or deleted.");
        return expense;
    }

    /// <summary>Enforces BR1-BR5; returns the normalized values.</summary>
    public static (string Currency, ExpenseCategory Category, string Description) Validate(ExpenseRequest req)
    {
        var errors = new Dictionary<string, string[]>();

        if (req.Amount <= 0) errors["amount"] = new[] { "Amount must be greater than zero." };
        else if (decimal.Round(req.Amount, 2) != req.Amount) errors["amount"] = new[] { "Amount can have at most 2 decimal places." };
        else if (req.Amount >= 10_000_000_000_000_000m) errors["amount"] = new[] { "Amount is too large." };

        var currency = req.Currency?.Trim().ToUpperInvariant() ?? "";
        if (!SupportedCurrencies.IsSupported(currency)) errors["currency"] = new[] { "Currency is not supported." };

        ExpenseCategory category = default;
        if (!EnumParsing.TryParseName(req.Category?.Replace(" ", ""), out category))
            errors["category"] = new[] { "Category is not valid." };

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (req.ExpenseDate == default) errors["expenseDate"] = new[] { "Date is required." };
        else if (req.ExpenseDate > today) errors["expenseDate"] = new[] { "Date cannot be in the future." };

        var description = req.Description?.Trim() ?? "";
        if (description.Length == 0) errors["description"] = new[] { "Description is required." };
        else if (description.Length > 500) errors["description"] = new[] { "Description must be 500 characters or fewer." };

        if (errors.Count > 0) throw new ValidationFailedException(errors);
        return (currency, category, description);
    }
}
