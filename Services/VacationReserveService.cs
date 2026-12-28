
using AdBudgetSystem.DTO;

namespace AdBudgetSystem.Services;

/// <summary>
/// Сервис расчёта денежного резерва на оплату отпусков.
/// </summary>
public class VacationReserveService
{
    /// <summary>
    /// Рассчитывает денежный резерв для оплаты оставшихся дней отпуска.
    /// </summary>
    public VacationReserveResponse Calculate(
        VacationReserveRequest request)
    {
        if (request.EmployeeId <= 0)
            throw new ArgumentException(
                "Некорректный идентификатор сотрудника.");

        if (request.RemainingVacationDays < 0)
            throw new ArgumentException(
                "Количество оставшихся дней отпуска не может быть отрицательным.");

        if (request.AverageDailyEarnings < 0)
            throw new ArgumentException(
                "Средний дневной заработок не может быть отрицательным.");

        decimal reserve = Math.Round(
            request.RemainingVacationDays *
            request.AverageDailyEarnings,
            2,
            MidpointRounding.AwayFromZero);

        return new VacationReserveResponse
        {
            EmployeeId = request.EmployeeId,
            RemainingVacationDays = request.RemainingVacationDays,
            AverageDailyEarnings = request.AverageDailyEarnings,
            VacationReserve = reserve
        };
    }
}
