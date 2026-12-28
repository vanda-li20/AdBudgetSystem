namespace AdBudgetSystem.Models;

/// <summary>
/// Модель рекламной кампании digital-агентства.
/// </summary>
public class Campaign
{
    /// <summary>Уникальный идентификатор кампании.</summary>
    public int Id { get; set; }

    /// <summary>Название рекламного канала (Google Ads, VK Реклама, Telegram Ads и т.д.).</summary>
    public string ChannelName { get; set; } = string.Empty;

    /// <summary>Выделенный бюджет кампании в рублях.</summary>
    public decimal Budget { get; set; }

    /// <summary>Ожидаемое количество показов.</summary>
    public decimal ExpectedImpressions { get; set; }

    /// <summary>Ожидаемое количество кликов.</summary>
    public decimal ExpectedClicks { get; set; }

    /// <summary>Исторический ROI канала (например, 1.8).</summary>
    public decimal HistoricalRoi { get; set; }
}