using ExpenseTracker.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public class CategoriesController : ControllerBase
{
    [HttpGet("categories")]
    public ActionResult<IEnumerable<string>> Categories() => Ok(Enum.GetNames<ExpenseCategory>());

    [HttpGet("currencies")]
    public ActionResult<IEnumerable<string>> Currencies() => Ok(SupportedCurrencies.All);
}
