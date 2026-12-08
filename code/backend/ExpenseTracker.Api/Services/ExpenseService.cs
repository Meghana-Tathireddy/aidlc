using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Services;

public class ExpenseService(AppDbContext db)
{
    public async Task<List<ExpenseDto>> ListAsync(CurrentUser me, string? status = null)
    {
        var q = db.Expenses.AsNoTracking()
            .Include(e => e.User).Include(e => e.DecidedBy)
            .Where(e => e.UserId == me.UserId);
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<ExpenseStatus>(status, true, out var s) || !Enum.GetNames<ExpenseStatus>().Contains(s.ToString()))
                throw Fail("status", "Unknown status.");
            q = q.Where(e => e.Status == s);
        }
        var items = await q.OrderByDescending(e => e.ExpenseDate).ThenByDescending(e => e.CreatedAt).ToListAsync();
        return items.Select(ExpenseDto.From).ToList();
    }

    public async Task<ExpenseDto> CreateAsync(CurrentUser me, ExpenseRequest req)
    {
        var (currency, category, description) = Validate(req);

        if (req.ResubmittedFromId is Guid sourceId)
        {
            var source = await db.Expenses.AsNoTracking().FirstOrDefaultAsync(e => e.Id == sourceId && e.UserId == me.UserId)
                         ?? throw new NotFoundException("The expense to resubmit was not found.");
            if (source.Status != ExpenseStatus.Rejected)
                throw new ConflictException("Only rejected expenses can be resubmitted.");
        }

        var expense = new Expense
        {
            UserId = me.UserId,
            Amount = req.Amount,
            Currency = currency,
            Category = category,
            ExpenseDate = req.ExpenseDate,
            Description = description,
            Status = ExpenseStatus.Pending,
            ResubmittedFromId = req.ResubmittedFromId,
            CreatedAt = DateTime.UtcNow
        };
        db.Expenses.Add(expense);
        await db.SaveChangesAsync();
        return await LoadDtoAsync(expense.Id);
    }

    public async Task<ExpenseDto> UpdateAsync(CurrentUser me, Guid id, ExpenseRequest req)
    {
        var expense = await db.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == me.UserId)
                      ?? throw new NotFoundException();
        if (expense.Status != ExpenseStatus.Pending)
            throw new ConflictException("Only pending expenses can be edited.");
        var (currency, category, description) = Validate(req);
        expense.Amount = req.Amount;
        expense.Currency = currency;
        expense.Category = category;
        expense.ExpenseDate = req.ExpenseDate;
        expense.Description = description;
        await db.SaveChangesAsync();
        return await LoadDtoAsync(expense.Id);
    }

    public async Task DeleteAsync(CurrentUser me, Guid id)
    {
        var expense = await db.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == me.UserId)
                      ?? throw new NotFoundException();
        if (expense.Status != ExpenseStatus.Pending)
            throw new ConflictException("Only pending expenses can be deleted.");
        db.Expenses.Remove(expense);
        await db.SaveChangesAsync();
    }

    private async Task<ExpenseDto> LoadDtoAsync(Guid id)
    {
        var e = await db.Expenses.AsNoTracking().Include(x => x.User).Include(x => x.DecidedBy).FirstAsync(x => x.Id == id);
        return ExpenseDto.From(e);
    }

    public static (string Currency, ExpenseCategory Category, string Description) Validate(ExpenseRequest req)
    {
        var errors = new Dictionary<string, string[]>();

        if (req.Amount <= 0) errors["amount"] = ["Amount must be greater than 0."];
        else if (decimal.Round(req.Amount, 2) != req.Amount) errors["amount"] = ["Amount can have at most 2 decimal places."];
        else if (req.Amount > 9_999_999_999_999m) errors["amount"] = ["Amount is too large."];

        var currency = (req.Currency ?? string.Empty).Trim().ToUpperInvariant();
        if (!SupportedCurrencies.IsSupported(currency)) errors["currency"] = ["Currency is not supported."];

        var category = ExpenseCategory.Other;
        var catText = (req.Category ?? string.Empty).Trim();
        var match = Enum.GetNames<ExpenseCategory>().FirstOrDefault(n => n.Equals(catText, StringComparison.OrdinalIgnoreCase));
        if (match is null) errors["category"] = ["Category is not valid."];
        else category = Enum.Parse<ExpenseCategory>(match);

        if (req.ExpenseDate > DateOnly.FromDateTime(DateTime.UtcNow))
            errors["expenseDate"] = ["Date cannot be in the future."];
        if (req.ExpenseDate == default) errors["expenseDate"] = ["Date is required."];

        var description = (req.Description ?? string.Empty).Trim();
        if (description.Length == 0) errors["description"] = ["Description is required."];
        else if (description.Length > 500) errors["description"] = ["Description must be 500 characters or fewer."];

        if (errors.Count > 0) throw new ValidationFailedException(errors);
        return (currency, category, description);
    }

    private static ValidationFailedException Fail(string field, string message) =>
        new(new Dictionary<string, string[]> { [field] = [message] });
}
