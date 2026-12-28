
namespace AdBudgetSystem.DTO;

/// <summary>
/// Запрос на расчёт накопленных дней отпуска.
/// </summary>
public class VacationBalanceRequest
{
    /// <summary>
    /// Идентификатор сотрудника.
    /// </summary>
    public int EmployeeId { get; set; }

    /// <summary>
    /// Дата приёма сотрудника на работу.
    /// </summary>
    public DateTime HireDate { get; set; }

    /// <summary>
    /// Дата, на которую рассчитывается остаток отпуска.
    /// </summary>
    public DateTime CalculationDate { get; set; }

    /// <summary>
    /// Количество уже использованных дней отпуска.
    /// </summary>
    public decimal UsedVacationDays { get; set; }
}

/// <summary>
/// Результат расчёта накопленных дней отпуска.
/// </summary>
public class VacationBalanceResponse
{
    public int EmployeeId { get; set; }

    public int FullMonthsWorked { get; set; }

    public decimal AccruedVacationDays { get; set; }

    public decimal UsedVacationDays { get; set; }

    public decimal RemainingVacationDays { get; set; }

    public DateTime CalculationDate { get; set; }
}
