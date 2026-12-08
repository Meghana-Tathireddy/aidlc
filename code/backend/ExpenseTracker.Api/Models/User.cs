namespace ExpenseTracker.Api.Models;

public class User
{
    public Guid Id { get; set; }
    /// <summary>Stored lower-cased so lookups are case-insensitive.</summary>
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public Role Role { get; set; }
    public Guid TeamId { get; set; }
    public Team? Team { get; set; }
}
