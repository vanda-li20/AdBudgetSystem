
using System.Reflection;
using AdBudgetSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// Регистрация контроллеров.
builder.Services.AddControllers();

// Регистрация алгоритма оптимизации отпусков.
builder.Services.AddSingleton<VacationScheduleOptimizer>();

// Регистрация сервиса расчёта остатка дней отпуска.
builder.Services.AddSingleton<VacationBalanceService>();

// Регистрация сервиса расчёта денежного резерва.
builder.Services.AddSingleton<VacationReserveService>();

// Регистрация сервиса производственного календаря.
builder.Services.AddHttpClient<ProductionCalendarService>();

// Настройка Swagger.
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "VacationsService API",
        Version = "v1",
        Description = "Микросервис для планирования, проверки и оптимизации графика отпусков."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Настройка Swagger.
app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "VacationsService API v1"
    );
});

// Настройка обработки запросов.
app.UseAuthorization();

// Подключение контроллеров.
app.MapControllers();

// Запуск HTTP-сервера на порту 8080.
app.Urls.Add("http://0.0.0.0:8080");

app.Run();
