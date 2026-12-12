using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Backend.Auth;
using Backend.Data;
using Backend.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Настройка CORS для взаимодействия с frontend на http://localhost:5173 (ЛР12, Шаг 4)
const string FrontEndCorsPolicy = "FrontEndCorsPolicy";
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontEndCorsPolicy, policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// 2. Регистрация контроллеров
builder.Services.AddControllers();

// 3. Регистрация DbContext (PostgreSQL)
var connectionString = builder.Configuration.GetConnectionString("Default") 
    ?? "Host=localhost;Port=5432;Database=mfc_queue_db;Username=postgres;Password=postgres";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// 4. Сервисы аутентификации и бизнес-логики в DI
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITicketService, TicketService>();

// 5. Настройка JWT Bearer аутентификации
var jwtKey = builder.Configuration["Jwt:Key"] ?? "SecretKeyForCourseProjectMfcQueueSystem2026SecureKey!";
var issuer = builder.Configuration["Jwt:Issuer"] ?? "MfcQueueApi";
var audience = builder.Configuration["Jwt:Audience"] ?? "MfcQueueClient";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// 6. Подключение Swagger с поддержкой Bearer Token
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ИС МФЦ — Электронная очередь (Web API c JWT RBAC)",
        Version = "v1",
        Description = "Серверный REST API электронной очереди МФЦ (КГЭУ, 2026/2027)"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Введите JWT токен (без префикса Bearer)"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// 7. Применение миграций при запуске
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
        logger.LogWarning("EF Core Database.Migrate() пропущена (PostgreSQL не запущен): {Error}", ex.Message);
    }
}

// 8. Конвейер Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ИС МФЦ Web API v1");
        c.RoutePrefix = "swagger";
    });
}

// Применение политики CORS ДО аутентификации и контроллеров
app.UseCors(FrontEndCorsPolicy);

app.UseAuthentication();
app.UseAuthorization();

// 9. Служебные эндпоинты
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
    lab = "ЛР12: сквозная сборка (Vue 5173 + ASP.NET Core 5000 + PostgreSQL)",
    course = "РИС и Web (КГЭУ, 2026/2027)",
    port = 5000,
    cors = "http://localhost:5173 allowed"
}));

app.MapControllers();

app.Run();
