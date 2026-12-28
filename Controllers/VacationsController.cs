
using Microsoft.AspNetCore.Mvc;
using AdBudgetSystem.Models;
using AdBudgetSystem.DTO;
using AdBudgetSystem.Services;

namespace AdBudgetSystem.Controllers;

/// <summary>
/// Контроллер для управления заявками и графиком отпусков.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class VacationsController : ControllerBase
{
    private static readonly List<Vacation> Vacations = new();

    private readonly VacationScheduleOptimizer _optimizer;
    private readonly ProductionCalendarService _calendarService;

    public VacationsController(
        VacationScheduleOptimizer optimizer,
        ProductionCalendarService calendarService)
    {
        _optimizer = optimizer;
        _calendarService = calendarService;
    }

    /// <summary>
    /// Получает все заявки на отпуск.
    /// </summary>
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(Vacations);
    }

    /// <summary>
    /// Создаёт новую заявку на отпуск.
    /// </summary>
    [HttpPost]
    public IActionResult Post([FromBody] Vacation vacation)
    {
        if (vacation == null)
            return BadRequest("Заявка на отпуск не указана.");

        if (vacation.EmployeeId <= 0)
            return BadRequest("Некорректный идентификатор сотрудника.");

        if (string.IsNullOrWhiteSpace(vacation.Department))
            return BadRequest("Не указано подразделение.");

        if (vacation.VacationDays <= 0 || vacation.VacationDays > 365)
            return BadRequest("Некорректная продолжительность отпуска.");

        vacation.Id = Vacations.Count > 0
            ? Vacations.Max(v => v.Id) + 1
            : 1;

        vacation.CreatedAt = DateTime.UtcNow;
        vacation.Status = "Pending";

        Vacations.Add(vacation);

        return Ok(vacation);
    }

    /// <summary>
    /// Формирует оптимизированный годовой график отпусков
    /// с учётом производственного календаря.
    /// </summary>
    [HttpPost("schedule")]
    public async Task<IActionResult> BuildSchedule(
        [FromBody] VacationScheduleRequest request,
        CancellationToken cancellationToken)
    {
        if (request == null)
            return BadRequest("Запрос не указан.");

        if (string.IsNullOrWhiteSpace(request.Department))
            return BadRequest("Не указано подразделение.");

        if (request.Year < 2000 || request.Year > 9998)
            return BadRequest("Некорректный год.");

        if (request.Employees == null || request.Employees.Count == 0)
            return BadRequest("Список сотрудников пуст.");

        if (request.Employees.Any(e =>
            e.EmployeeId <= 0 ||
            e.VacationDays <= 0 ||
            e.VacationDays > 365))
        {
            return BadRequest(
                "В данных сотрудников обнаружены некорректные значения."
            );
        }

        try
        {
            // Получаем производственный календарь.
            var calendar = await _calendarService.GetCalendarAsync(
                request.Year,
                cancellationToken
            );

            // Строим график с учётом праздничных дней.
            var result = _optimizer.Optimize(request, calendar);

            return Ok(result);
        }
        catch (HttpRequestException)
        {
            return StatusCode(
                StatusCodes.Status502BadGateway,
                "Не удалось получить производственный календарь."
            );
        }
        catch (TaskCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            return StatusCode(
                StatusCodes.Status502BadGateway,
                "Истекло время ожидания ответа производственного календаря."
            );
        }
    }
}
