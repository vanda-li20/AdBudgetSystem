
using Microsoft.AspNetCore.Mvc;
using AdBudgetSystem.DTO;
using AdBudgetSystem.Services;

namespace AdBudgetSystem.Controllers;

/// <summary>
/// Контроллер расчёта денежного резерва на оплату отпусков.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class VacationReserveController : ControllerBase
{
    private readonly VacationReserveService _reserveService;

    public VacationReserveController(
        VacationReserveService reserveService)
    {
        _reserveService = reserveService;
    }

    /// <summary>
    /// Рассчитывает денежный резерв для оплаты оставшихся дней отпуска.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(
        typeof(VacationReserveResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Calculate(
        [FromBody] VacationReserveRequest request)
    {
        if (request == null)
            return BadRequest("Запрос не указан.");

        try
        {
            var result = _reserveService.Calculate(request);

            return Ok(result);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
    }
}
