using System.Security.Claims;
using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Services;

public record CurrentUser(Guid UserId, Guid TeamId, UserRole Role)
{
    public bool IsManager => Role == UserRole.Manager;
}

public static class CurrentUserAccessor
{
    public static CurrentUser From(ClaimsPrincipal principal)
    {
        var sub = principal.FindFirstValue("sub");
        var team = principal.FindFirstValue("teamId");
        var role = principal.FindFirstValue("role");
        if (!Guid.TryParse(sub, out var userId) || !Guid.TryParse(team, out var teamId)
            || !Enum.TryParse<UserRole>(role, out var parsedRole))
            throw new UnauthorizedAppException("Invalid token.");
        return new CurrentUser(userId, teamId, parsedRole);
    }
}
