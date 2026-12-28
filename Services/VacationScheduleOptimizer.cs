
using AdBudgetSystem.DTO;
using AdBudgetSystem.Models;

namespace AdBudgetSystem.Services;

/// <summary>
/// Оптимизация годового графика отпусков
/// с учётом производственного календаря.
/// </summary>
public class VacationScheduleOptimizer
{
    public VacationScheduleResponse Optimize(
        VacationScheduleRequest request,
        ProductionCalendarResponse calendar)
    {
        var response = new VacationScheduleResponse
        {
            Department = request.Department,
            Year = request.Year
        };

        if (request.Employees == null || request.Employees.Count == 0)
            return response;

        // Получаем даты государственных нерабочих праздников.
        var holidays = calendar.Holidays
            .Select(h => DateOnly.FromDateTime(h.Date))
            .ToHashSet();

        // Максимальное количество сотрудников,
        // которые могут одновременно находиться в отпуске.
        int maxEmployeesOnVacation = Math.Max(
            1,
            (int)Math.Floor(request.Employees.Count * 0.30)
        );

        var assignedVacations = new List<VacationScheduleItem>();

        // Сортировка по приоритету и стажу.
        var employees = request.Employees
            .OrderByDescending(e => e.Priority)
            .ThenByDescending(e => e.ExperienceMonths)
            .ToList();

        int conflictsResolved = 0;
        int satisfiedWishes = 0;

        foreach (var employee in employees)
        {
            if (employee.VacationDays <= 0 ||
                employee.VacationDays > 365)
            {
                continue;
            }

            var desiredMonths = employee.DesiredMonths
                .Where(m => m >= 1 && m <= 12)
                .Distinct()
                .ToList();

            if (desiredMonths.Count == 0)
                desiredMonths = Enumerable.Range(1, 12).ToList();

            DateTime? selectedStartDate = null;
            DateTime? selectedEndDate = null;

            // Сначала ищем подходящую дату в желаемых месяцах.
            foreach (int month in desiredMonths)
            {
                var possibleDates = GetMondaysInMonth(
                    request.Year,
                    month
                );

                foreach (var startDate in possibleDates)
                {
                    if (!TryCalculateEndDate(
                        startDate,
                        employee.VacationDays,
                        holidays,
                        request.Year,
                        out DateTime endDate))
                    {
                        continue;
                    }

                    if (CanSchedule(
                        startDate,
                        endDate,
                        assignedVacations,
                        maxEmployeesOnVacation))
                    {
                        selectedStartDate = startDate;
                        selectedEndDate = endDate;
                        break;
                    }
                }

                if (selectedStartDate.HasValue)
                    break;
            }

            // Если желаемые месяцы заняты,
            // ищем свободную дату в течение года.
            if (!selectedStartDate.HasValue)
            {
                conflictsResolved++;

                var allDates = Enumerable.Range(1, 12)
                    .SelectMany(month => GetMondaysInMonth(
                        request.Year,
                        month))
                    .OrderBy(date => date)
                    .ToList();

                foreach (var startDate in allDates)
                {
                    if (!TryCalculateEndDate(
                        startDate,
                        employee.VacationDays,
                        holidays,
                        request.Year,
                        out DateTime endDate))
                    {
                        continue;
                    }

                    if (CanSchedule(
                        startDate,
                        endDate,
                        assignedVacations,
                        maxEmployeesOnVacation))
                    {
                        selectedStartDate = startDate;
                        selectedEndDate = endDate;
                        break;
                    }
                }
            }

            if (!selectedStartDate.HasValue ||
                !selectedEndDate.HasValue)
            {
                continue;
            }

            bool wishSatisfied = desiredMonths.Contains(
                selectedStartDate.Value.Month
            );

            if (wishSatisfied)
                satisfiedWishes++;

            assignedVacations.Add(new VacationScheduleItem
            {
                EmployeeId = employee.EmployeeId,
                StartDate = selectedStartDate.Value,
                EndDate = selectedEndDate.Value,
                VacationDays = employee.VacationDays,
                DesiredMonth = selectedStartDate.Value.Month,
                WishSatisfied = wishSatisfied
            });
        }

        response.Schedule = assignedVacations
            .OrderBy(v => v.StartDate)
            .ToList();

        response.ConflictsResolved = conflictsResolved;

        response.SatisfactionIndex = assignedVacations.Count == 0
            ? 0
            : Math.Round(
                (double)satisfiedWishes / assignedVacations.Count * 100,
                2
            );

        response.LoadByMonth = CalculateMonthlyLoad(
            request.Year,
            request.Employees.Count,
            assignedVacations
        );

        return response;
    }

    /// <summary>
    /// Получает понедельники указанного месяца.
    /// </summary>
    private List<DateTime> GetMondaysInMonth(
        int year,
        int month)
    {
        var dates = new List<DateTime>();

        var date = new DateTime(year, month, 1);

        while (date.DayOfWeek != DayOfWeek.Monday)
            date = date.AddDays(1);

        while (date.Month == month)
        {
            dates.Add(date);
            date = date.AddDays(7);
        }

        return dates;
    }

    /// <summary>
    /// Рассчитывает дату окончания отпуска.
    /// Государственные нерабочие праздники
    /// не включаются в количество дней отпуска.
    /// </summary>
    private bool TryCalculateEndDate(
        DateTime startDate,
        int vacationDays,
        HashSet<DateOnly> holidays,
        int year,
        out DateTime endDate)
    {
        int countedDays = 0;

        var currentDate = startDate;

        while (countedDays < vacationDays)
        {
            if (currentDate.Year != year)
            {
                endDate = default;
                return false;
            }

            var dateOnly = DateOnly.FromDateTime(currentDate);

            if (!holidays.Contains(dateOnly))
            {
                countedDays++;
            }

            if (countedDays < vacationDays)
                currentDate = currentDate.AddDays(1);
        }

        endDate = currentDate;
        return true;
    }

    /// <summary>
    /// Проверяет возможность размещения отпуска
    /// с учётом максимальной загрузки отдела.
    /// </summary>
    private bool CanSchedule(
        DateTime startDate,
        DateTime endDate,
        List<VacationScheduleItem> assignedVacations,
        int maxEmployeesOnVacation)
    {
        for (
            var date = startDate;
            date <= endDate;
            date = date.AddDays(1))
        {
            int employeesOnVacation = assignedVacations.Count(v =>
                date >= v.StartDate && date <= v.EndDate
            );

            if (employeesOnVacation >= maxEmployeesOnVacation)
                return false;
        }

        return true;
    }

    /// <summary>
    /// Рассчитывает максимальную ежедневную загрузку отдела
    /// по каждому месяцу в процентах.
    /// </summary>
    private Dictionary<int, double> CalculateMonthlyLoad(
        int year,
        int totalEmployees,
        List<VacationScheduleItem> vacations)
    {
        var result = new Dictionary<int, double>();

        for (int month = 1; month <= 12; month++)
        {
            int maxCount = 0;

            int daysInMonth = DateTime.DaysInMonth(year, month);

            for (int day = 1; day <= daysInMonth; day++)
            {
                var date = new DateTime(year, month, day);

                int currentCount = vacations.Count(v =>
                    date >= v.StartDate && date <= v.EndDate
                );

                maxCount = Math.Max(maxCount, currentCount);
            }

            result[month] = totalEmployees == 0
                ? 0
                : Math.Round(
                    (double)maxCount / totalEmployees * 100,
                    2
                );
        }

        return result;
    }
}
