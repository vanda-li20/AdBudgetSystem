
namespace AdBudgetSystem.DTO;

/// <summary>
/// Запрос на расчёт денежного резерва отпускных.
/// </summary>
public class VacationReserveRequest
{
    /// <summary>
    /// Идентификатор сотрудника.
    /// </summary>
    public int EmployeeId { get; set; }

    /// <summary>
    /// Количество оставшихся дней отпуска.
    /// </summary>
    public decimal RemainingVacationDays { get; set; }

    /// <summary>
    /// Средний дневной заработок сотрудника.
    /// </summary>
    public decimal AverageDailyEarnings { get; set; }
}

/// <summary>
/// Результат расчёта денежного резерва отпускных.
/// </summary>
public class VacationReserveResponse
{
    public int EmployeeId { get; set; }

    public decimal RemainingVacationDays { get; set; }

    public decimal AverageDailyEarnings { get; set; }

    public decimal VacationReserve { get; set; }
}
