using Microsoft.AspNetCore.Mvc;
using AdBudgetSystem.Models;
using AdBudgetSystem.Services;

namespace AdBudgetSystem.Controllers;

/// <summary>
/// Контроллер для управления рекламными кампаниями и расчёта
/// оптимизированного распределения рекламного бюджета.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CampaignsController : ControllerBase
{
    private static readonly List<Campaign> Campaigns = new()
    {
        new Campaign { Id = 1, ChannelName = "Google Ads", Budget = 100000m, ExpectedImpressions = 500000, ExpectedClicks = 12000, HistoricalRoi = 1.8m },
        new Campaign { Id = 2, ChannelName = "VK Реклама", Budget = 80000m, ExpectedImpressions = 700000, ExpectedClicks = 9000, HistoricalRoi = 1.2m },
        new Campaign { Id = 3, ChannelName = "Telegram Ads", Budget = 60000m, ExpectedImpressions = 400000, ExpectedClicks = 15000, HistoricalRoi = 2.4m }
    };

    private readonly BudgetOptimizer _optimizer = new();

    /// <summary>
    /// Получить список всех рекламных кампаний.
    /// </summary>
    /// <returns>Массив кампаний с бюджетами и историческим ROI.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Campaign>), StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        return Ok(Campaigns);
    }

    /// <summary>
    /// Получить оптимизированное распределение общего бюджета
    /// пропорционально историческому ROI каналов.
    /// </summary>
    /// <returns>Массив с рассчитанным полем optimizedBudget для каждого канала.</returns>
    [HttpGet("optimize")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetOptimized()
    {
        var result = _optimizer.GetAllocate(Campaigns);
        return Ok(result);
    }

    /// <summary>
    /// Добавить новую рекламную кампанию.
    /// </summary>
    /// <param name="campaign">Данные кампании: название канала, бюджет, показы, клики, ROI.</param>
    /// <returns>Созданная кампания с присвоенным идентификатором.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Campaign), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Post([FromBody] Campaign campaign)
    {
        if (campaign == null) return BadRequest("Campaign is required");
        campaign.Id = Campaigns.Count > 0 ? Campaigns.Max(c => c.Id) + 1 : 1;
        Campaigns.Add(campaign);
        return CreatedAtAction(nameof(Get), new { id = campaign.Id }, campaign);
    }
}