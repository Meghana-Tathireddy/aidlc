using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/expenses")]
public class ExpensesController(ExpenseService expenses, SummaryService summary) : ControllerBase
{
    private CurrentUser Me => CurrentUserAccessor.From(User);

    [HttpGet]
    public async Task<ActionResult<List<ExpenseDto>>> List([FromQuery] string? status) =>
        Ok(await expenses.ListAsync(Me, status));

    [HttpPost]
    public async Task<ActionResult<ExpenseDto>> Create([FromBody] ExpenseRequest request)
    {
        var created = await expenses.CreateAsync(Me, request);
        return Created($"/api/expenses/{created.Id}", created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ExpenseDto>> Update(Guid id, [FromBody] ExpenseRequest request) =>
        Ok(await expenses.UpdateAsync(Me, id, request));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await expenses.DeleteAsync(Me, id);
        return NoContent();
    }

    [HttpGet("summary")]
    public async Task<ActionResult<SummaryDto>> Summary([FromQuery] string? month) =>
        Ok(await summary.MonthlyAsync(Me, month));
}
