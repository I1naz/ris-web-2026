using Backend.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Регистрация контроллеров
builder.Services.AddControllers();

// 2. Регистрация сервисов в контейнере внедрения зависимостей (DI)
builder.Services.AddScoped<ITicketService, TicketService>();

// 3. Подключение Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "ИС МФЦ — Электронная очередь (Web API)",
        Version = "v1",
        Description = "Учебный каркас Web API по курсу «РИС и Web» (КГЭУ, 2026/2027)"
    });
});

var app = builder.Build();

// 4. Настройка Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ИС МФЦ Web API v1");
        c.RoutePrefix = "swagger";
    });
}

// 5. Служебный эндпоинт проверки доступности процесса (Liveness Probe, Шаг F)
// Не принимает параметров и тела заявки: возвращает 200 OK и статус Healthy
app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    check = "liveness",
    timestamp = DateTime.UtcNow
}));

// 6. Служебный эндпоинт информации о приложении (Шаг F)
app.MapGet("/info", (IWebHostEnvironment env) => Results.Ok(new
{
    application = "ИС Управления приемом граждан и электронной очередью МФЦ (Web API)",
    environment = env.EnvironmentName,
    lab = "ЛР7: каркас ASP.NET Core Web API",
    course = "РИС и Web (КГЭУ, 2026/2027)",
    port = 5000,
    storageNote = "Данные заявок хранятся в оперативной памяти процесса; персистентность в PostgreSQL реализуется в ЛР9-10"
}));

app.MapControllers();

app.Run();
