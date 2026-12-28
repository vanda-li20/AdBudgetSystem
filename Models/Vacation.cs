
namespace AdBudgetSystem.Models;

/// <summary>
/// Модель заявки сотрудника на отпуск.
/// </summary>
public class Vacation
{
    public int Id { get; set; }

    /// <summary>Идентификатор сотрудника из HR.ServiceA.</summary>
    public int EmployeeId { get; set; }

    /// <summary>Подразделение сотрудника.</summary>
    public string Department { get; set; } = string.Empty;

    /// <summary>Стаж сотрудника в месяцах.</summary>
    public int ExperienceMonths { get; set; }

    /// <summary>Желаемый месяц отпуска.</summary>
    public int DesiredMonth { get; set; }

    /// <summary>Количество запрашиваемых дней.</summary>
    public int VacationDays { get; set; }

    /// <summary>Приоритет заявки.</summary>
    public int Priority { get; set; }

    /// <summary>Фактическая дата начала отпуска.</summary>
    public DateTime? StartDate { get; set; }

    /// <summary>Фактическая дата окончания отпуска.</summary>
    public DateTime? EndDate { get; set; }

    /// <summary>Статус заявки.</summary>
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
