using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Authorize]
public class TeamExpensesController(ReviewService review) : ControllerBase
{
    private CurrentUser Me => CurrentUserAccessor.From(User);

    [HttpGet("api/team/expenses/pending")]
    public async Task<ActionResult<List<ExpenseDto>>> Pending() =>
        Ok(await review.PendingForTeamAsync(Me));

    [HttpPost("api/expenses/{id:guid}/approve")]
    public async Task<ActionResult<ExpenseDto>> Approve(Guid id, [FromBody] DecisionRequest? body) =>
        Ok(await review.DecideAsync(Me, id, true, body?.Comment));

    [HttpPost("api/expenses/{id:guid}/reject")]
    public async Task<ActionResult<ExpenseDto>> Reject(Guid id, [FromBody] DecisionRequest? body) =>
        Ok(await review.DecideAsync(Me, id, false, body?.Comment));
}
