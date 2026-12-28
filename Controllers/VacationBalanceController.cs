
using Microsoft.AspNetCore.Mvc;
using AdBudgetSystem.DTO;
using AdBudgetSystem.Services;

namespace AdBudgetSystem.Controllers;

/// <summary>
/// Контроллер расчёта накопленных и оставшихся дней отпуска.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class VacationBalanceController : ControllerBase
{
    private readonly VacationBalanceService _balanceService;

    public VacationBalanceController(
        VacationBalanceService balanceService)
    {
        _balanceService = balanceService;
    }

    /// <summary>
    /// Рассчитывает накопленные и оставшиеся дни отпуска сотрудника.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(
        typeof(VacationBalanceResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Calculate(
        [FromBody] VacationBalanceRequest request)
    {
        if (request == null)
            return BadRequest("Запрос не указан.");

        try
        {
            var result = _balanceService.Calculate(request);

            return Ok(result);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
    }
}
