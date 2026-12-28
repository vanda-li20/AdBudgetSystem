
using Microsoft.AspNetCore.Mvc;
using AdBudgetSystem.Models;
using AdBudgetSystem.Services;

namespace AdBudgetSystem.Controllers;

/// <summary>
/// Контроллер получения производственного календаря.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductionCalendarController : ControllerBase
{
    private readonly ProductionCalendarService _calendarService;

    public ProductionCalendarController(
        ProductionCalendarService calendarService)
    {
        _calendarService = calendarService;
    }

    /// <summary>
    /// Получает производственный календарь за выбранный год.
    /// </summary>
    [HttpGet("{year}")]
    [ProducesResponseType(typeof(ProductionCalendarResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> GetCalendar(
        int year,
        CancellationToken cancellationToken)
    {
        if (year < 2000 || year > 9998)
        {
            return BadRequest("Некорректный год.");
        }

        try
        {
            var calendar = await _calendarService.GetCalendarAsync(
                year,
                cancellationToken
            );

            return Ok(calendar);
        }
        catch (HttpRequestException)
        {
            return StatusCode(
                StatusCodes.Status502BadGateway,
                "Не удалось получить производственный календарь от внешнего API."
            );
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return StatusCode(
                StatusCodes.Status502BadGateway,
                "Время ожидания ответа внешнего API истекло."
            );
        }
    }
}
