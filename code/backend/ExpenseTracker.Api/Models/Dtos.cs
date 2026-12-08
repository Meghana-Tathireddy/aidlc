namespace ExpenseTracker.Api.Models;

public record LoginRequest(string Email, string Password);

public record UserDto(Guid Id, string Email, string FullName, string Role, Guid TeamId);

public record LoginResponse(string Token, UserDto User);

public record ExpenseRequest(
    decimal Amount,
    string Currency,
    string Category,
    DateOnly ExpenseDate,
    string Description,
    Guid? ResubmittedFromId);

public record DecisionRequest(string? Comment);

public record ExpenseDto(
    Guid Id,
    decimal Amount,
    string Currency,
    string Category,
    DateOnly ExpenseDate,
    string Description,
    string Status,
    Guid OwnerId,
    string OwnerName,
    string? DecidedByName,
    DateTime? DecidedAt,
    string? DecisionComment,
    Guid? ResubmittedFromId,
    DateTime CreatedAt)
{
    public static ExpenseDto From(Expense e) => new(
        e.Id,
        e.Amount,
        e.Currency,
        e.Category.ToString(),
        e.ExpenseDate,
        e.Description,
        e.Status.ToString(),
        e.UserId,
        e.User?.FullName ?? string.Empty,
        e.DecidedBy?.FullName,
        e.DecidedAt,
        e.DecisionComment,
        e.ResubmittedFromId,
        e.CreatedAt);
}

public record SummaryRowDto(string Category, string Currency, decimal ApprovedTotal, decimal PendingTotal);

public record MonthlySummaryDto(string Month, IReadOnlyList<SummaryRowDto> Rows);
