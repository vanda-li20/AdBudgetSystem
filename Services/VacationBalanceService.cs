
using AdBudgetSystem.DTO;

namespace AdBudgetSystem.Services;

/// <summary>
/// Сервис расчёта накопленных и оставшихся дней отпуска.
/// </summary>
public class VacationBalanceService
{
    private const decimal VacationDaysPerMonth = 2.33m;

    /// <summary>
    /// Рассчитывает остаток дней отпуска сотрудника
    /// на выбранную дату.
    /// </summary>
    public VacationBalanceResponse Calculate(
        VacationBalanceRequest request)
    {
        if (request.EmployeeId <= 0)
            throw new ArgumentException(
                "Некорректный идентификатор сотрудника.");

        if (request.HireDate == default)
            throw new ArgumentException(
                "Не указана дата приёма на работу.");

        if (request.CalculationDate == default)
            throw new ArgumentException(
                "Не указана дата расчёта.");

        if (request.HireDate.Date > request.CalculationDate.Date)
            throw new ArgumentException(
                "Дата приёма на работу не может быть позже даты расчёта.");

        if (request.UsedVacationDays < 0)
            throw new ArgumentException(
                "Количество использованных дней не может быть отрицательным.");

        int fullMonthsWorked = CalculateFullMonths(
            request.HireDate.Date,
            request.CalculationDate.Date);

        decimal accruedDays = Math.Round(
            fullMonthsWorked * VacationDaysPerMonth,
            2,
            MidpointRounding.AwayFromZero);

        decimal remainingDays = Math.Round(
            accruedDays - request.UsedVacationDays,
            2);

        return new VacationBalanceResponse
        {
            EmployeeId = request.EmployeeId,
            FullMonthsWorked = fullMonthsWorked,
            AccruedVacationDays = accruedDays,
            UsedVacationDays = request.UsedVacationDays,
            RemainingVacationDays = remainingDays,
            CalculationDate = request.CalculationDate.Date
        };
    }

    /// <summary>
    /// Определяет количество полных календарных месяцев работы.
    /// </summary>
    private int CalculateFullMonths(
        DateTime hireDate,
        DateTime calculationDate)
    {
        int months =
            (calculationDate.Year - hireDate.Year) * 12
            + calculationDate.Month - hireDate.Month;

        if (calculationDate.Day < hireDate.Day)
            months--;

        return Math.Max(0, months);
    }
}
