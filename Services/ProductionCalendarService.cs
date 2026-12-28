
using System.Net.Http.Json;
using AdBudgetSystem.Models;

namespace AdBudgetSystem.Services;

/// <summary>
/// Сервис получения производственного календаря
/// из внешнего API.
/// </summary>
public class ProductionCalendarService
{
    private readonly HttpClient _httpClient;

    private const string ApiUrl = "https://calendar.kuzyak.in";

    public ProductionCalendarService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(ApiUrl);
    }

    /// <summary>
    /// Получает производственный календарь за указанный год.
    /// </summary>
    public async Task<ProductionCalendarResponse> GetCalendarAsync(
        int year,
        CancellationToken cancellationToken = default)
    {
        if (year < 2000 || year > 9998)
        {
            throw new ArgumentException(
                "Указан некорректный год.",
                nameof(year)
            );
        }

        var calendar = await _httpClient.GetFromJsonAsync<ProductionCalendarResponse>(
            $"/api/calendar/{year}/holidays",
            cancellationToken
        );

        if (calendar == null)
        {
            throw new HttpRequestException(
                "Внешний API не вернул данные производственного календаря."
            );
        }

        return calendar;
    }
}
