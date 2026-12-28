
namespace AdBudgetSystem.DTO;

/// <summary>
/// Данные одного сотрудника для построения графика отпусков.
/// </summary>
public class ScheduleEmployeeDto
{
    public int EmployeeId { get; set; }

    public int ExperienceMonths { get; set; }

    public List<int> DesiredMonths { get; set; } = new();

    public int Priority { get; set; }

    public int VacationDays { get; set; }
}

/// <summary>
/// Запрос на построение годового графика отпусков.
/// </summary>
public class VacationScheduleRequest
{
    public string Department { get; set; } = string.Empty;

    public int Year { get; set; }

    public List<ScheduleEmployeeDto> Employees { get; set; } = new();
}

/// <summary>
/// Информация об отпуске сотрудника в графике.
/// </summary>
public class VacationScheduleItem
{
    public int EmployeeId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int VacationDays { get; set; }

    public int DesiredMonth { get; set; }

    public bool WishSatisfied { get; set; }
}

/// <summary>
/// Результат оптимизации годового графика отпусков.
/// </summary>
public class VacationScheduleResponse
{
    public string Department { get; set; } = string.Empty;

    public int Year { get; set; }

    public List<VacationScheduleItem> Schedule { get; set; } = new();

    public double SatisfactionIndex { get; set; }

    public int ConflictsResolved { get; set; }

    public Dictionary<int, double> LoadByMonth { get; set; } = new();
}
