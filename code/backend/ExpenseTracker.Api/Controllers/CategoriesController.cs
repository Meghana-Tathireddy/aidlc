using ExpenseTracker.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Authorize]
public class CategoriesController : ControllerBase
{
    [HttpGet("api/categories")]
    public ActionResult<IEnumerable<OptionDto>> Categories() =>
        Ok(Enum.GetValues<ExpenseCategory>().Select(c => new OptionDto(c.ToString(), EnumParsing.Label(c))));

    [HttpGet("api/currencies")]
    public ActionResult<IEnumerable<string>> Currencies() => Ok(SupportedCurrencies.All);
}
