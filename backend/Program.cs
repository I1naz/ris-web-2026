using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Регистрация контроллеров
builder.Services.AddControllers();

// 2. Подключение строки соединения и регистрация DbContext (PostgreSQL / Npgsql)
var connectionString = builder.Configuration.GetConnectionString("Default") 
    ?? "Host=localhost;Port=5432;Database=mfc_queue_db;Username=postgres;Password=postgres";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// 3. Регистрация сервисов в DI
builder.Services.AddScoped<ITicketService, TicketService>();

// 4. Подключение Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "ИС МФЦ — Электронная очередь (Web API)",
        Version = "v1",
        Description = "Серверный REST API электронной очереди МФЦ (КГЭУ, 2026/2027)"
    });
});

var app = builder.Build();

// 5. Автоматическое применение миграций при запуске (если база доступна)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        if (db.Database.IsRelational())
        {
            db.Database.Migrate();
        }
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogWarning("EF Core Database.Migrate() пропущена (PostgreSQL не запущен локально): {Error}", ex.Message);
    }
}

// 6. Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ИС МФЦ Web API v1");
        c.RoutePrefix = "swagger";
    });
}

// 7. Служебные эндпоинты
app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    check = "liveness",
    timestamp = DateTime.UtcNow
}));

app.MapGet("/info", (IWebHostEnvironment env) => Results.Ok(new
{
    application = "ИС Управления приемом граждан и электронной очередью МФЦ (Web API)",
    environment = env.EnvironmentName,
    lab = "ЛР10: сервер пишет в базу (EF Core + PostgreSQL)",
    course = "РИС и Web (КГЭУ, 2026/2027)",
    port = 5000,
    storage = "PostgreSQL via EF Core"
}));

app.MapControllers();

app.Run();
