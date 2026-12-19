using CateringLab.Cli;
using CateringLab.Data;
using CateringLab.Repositories;
using CateringLab.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

if (args.Contains("--console") || args.Contains("--demo")) { await ConsoleRunner.RunAsync(args); return; }
var builder = WebApplication.CreateBuilder(args);
if (builder.Configuration["urls"] is null) builder.WebHost.UseUrls("http://localhost:5050");
builder.Services.AddControllers().AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddDbContext<CateringDbContext>();
builder.Services.AddScoped<IDishRepository, DishRepository>();
builder.Services.AddScoped<DishService>();
builder.Services.AddScoped<OrderRepository>();
builder.Services.AddScoped<OrderService>();
var app = builder.Build();
using (var scope = app.Services.CreateScope()) await scope.ServiceProvider.GetRequiredService<CateringDbContext>().Database.MigrateAsync();
app.Use(async (context, next) => {
    try { await next(); }
    catch (ServiceException ex) { await Results.Problem(statusCode: ex.StatusCode, title: ex.Message).ExecuteAsync(context); }
    catch (Exception ex) {
        app.Logger.LogError(ex, "Ошибка обработки запроса");
        await Results.Problem(statusCode: 500, title: "Внутренняя ошибка сервиса").ExecuteAsync(context);
    }
});
app.MapControllers();
app.MapGet("/", () => new { service = "Учёт заказов кафе", endpoints = new[] { "/api/dishes", "/api/orders" } });
app.Run();
