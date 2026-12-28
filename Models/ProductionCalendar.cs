
namespace AdBudgetSystem.Models;

/// <summary>
/// Ответ внешнего API производственного календаря.
/// </summary>
public class ProductionCalendarResponse
{
    public int Year { get; set; }

    public List<ProductionCalendarDay> Holidays { get; set; } = new();

    public List<ProductionCalendarDay> ShortDays { get; set; } = new();

    public List<ProductionCalendarDay> TransferredHolidays { get; set; } = new();

    public List<ProductionCalendarDay> WorkingWeekends { get; set; } = new();
}

/// <summary>
/// День производственного календаря.
/// </summary>
public class ProductionCalendarDay
{
    public DateTime Date { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime? From { get; set; }
}
