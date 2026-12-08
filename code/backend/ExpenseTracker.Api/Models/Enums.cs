using System.Text.RegularExpressions;

namespace ExpenseTracker.Api.Models;

public enum Role { Employee, Manager }

public enum ExpenseStatus { Pending, Approved, Rejected }

public enum ExpenseCategory { Travel, Meals, Accommodation, OfficeSupplies, Software, Training, Other }

public static class EnumParsing
{
    /// <summary>Parses an enum by name only (case-insensitive); numeric strings are rejected.</summary>
    public static bool TryParseName<T>(string? value, out T result) where T : struct, Enum
    {
        result = default;
        if (string.IsNullOrWhiteSpace(value)) return false;
        var trimmed = value.Trim();
        if (!trimmed.All(char.IsLetter)) return false;
        return Enum.TryParse(trimmed, true, out result) && Enum.IsDefined(result);
    }

    public static string Label(ExpenseCategory category) =>
        Regex.Replace(category.ToString(), "(?<=[a-z])(?=[A-Z])", " ");
}
