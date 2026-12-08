using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Authorize(Roles = "Manager")]
[Route("api")]
public class TeamExpensesController(ReviewService review) : ControllerBase
{
    private CurrentUser Me => CurrentUserAccessor.From(User);

    [HttpGet("team/expenses/pending")]
    public async Task<ActionResult<List<ExpenseDto>>> Pending() =>
        Ok(await review.PendingForTeamAsync(Me));

    [HttpPost("expenses/{id:guid}/approve")]
    public async Task<ActionResult<ExpenseDto>> Approve(Guid id, DecisionRequest? request) =>
        Ok(await review.ApproveAsync(Me, id, request?.Comment));

    [HttpPost("expenses/{id:guid}/reject")]
    public async Task<ActionResult<ExpenseDto>> Reject(Guid id, DecisionRequest? request) =>
        Ok(await review.RejectAsync(Me, id, request?.Comment));
}
