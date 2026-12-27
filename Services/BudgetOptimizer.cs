using AdBudgetSystem.Models;

namespace AdBudgetSystem.Services;

public class BudgetOptimizer
{
    public decimal GetRoiSum(IEnumerable<Campaign> campaigns)
        => campaigns.Sum(c => c.HistoricalRoi);

    public List<object> GetAllocate(IEnumerable<Campaign> campaigns)
    {
        var list = campaigns.ToList();
        var totalBudget = list.Sum(c => c.Budget);
        var roiSum = GetRoiSum(list);

        return list.Select(c => (object)new
        {
            c.ChannelName,
            c.Budget,
            OptimizedBudget = roiSum > 0
                ? Math.Round(c.HistoricalRoi / roiSum * totalBudget, 2)
                : 0,
            c.HistoricalRoi,
            c.ExpectedImpressions
        }).ToList();
    }
}