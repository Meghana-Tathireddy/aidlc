namespace ExpenseTracker.Api.Models;

public static class SupportedCurrencies
{
    public static readonly IReadOnlyList<string> All = new[]
    {
        "USD", "EUR", "GBP", "INR", "JPY", "CAD", "AUD", "CHF", "CNY", "SEK", "NZD", "SGD"
    };

    public static bool IsSupported(string? code) =>
        code is not null && All.Contains(code.Trim().ToUpperInvariant());
}
