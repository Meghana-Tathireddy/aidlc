using System.Security.Claims;
using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Services;

public record CurrentUser(Guid Id, Guid TeamId, Role Role)
{
    public bool IsManager => Role == Role.Manager;
}

public static class CurrentUserAccessor
{
    public const string TeamIdClaim = "teamId";

    /// <summary>Builds the caller from validated JWT claims; throws 401 if the token lacks them.</summary>
    public static CurrentUser From(ClaimsPrincipal principal)
    {
        var id = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        var team = principal.FindFirstValue(TeamIdClaim);
        var role = principal.FindFirstValue(ClaimTypes.Role);
        if (!Guid.TryParse(id, out var userId) || !Guid.TryParse(team, out var teamId)
            || !EnumParsing.TryParseName<Role>(role, out var r))
            throw new UnauthorizedAppException("Invalid token.");
        return new CurrentUser(userId, teamId, r);
    }
}
