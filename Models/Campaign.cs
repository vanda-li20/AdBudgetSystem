namespace AdBudgetSystem.Models;

public class Campaign
{
    public int Id { get; set; }
    public string ChannelName { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public decimal ExpectedImpressions { get; set; }
    public decimal ExpectedClicks { get; set; }
    public decimal HistoricalRoi { get; set; }
}