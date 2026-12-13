using LabAccess.Api.Data;
using LabAccess.Api.Models;
using LabAccess.Api.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // Единый вид ответа 400: «Проверьте поля» + понятные сообщения по полям.
        // Технические детали разбора JSON (типы .NET, позиции символов) клиенту не отдаём.
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = new Dictionary<string, string[]>();
            foreach (var (key, entry) in context.ModelState)
            {
                if (entry.Errors.Count == 0) continue;

                if (key.StartsWith("$.") )
                {
                    // Неверный тип значения: "$.laboratoryId" -> "laboratoryId"
                    errors[key[2..]] = new[] { "неверный тип значения" };
                }
                else if (key == "$" || key == "" || key == "dto")
                {
                    // Тело не пришло или это не JSON
                    errors["body"] = new[] { "тело запроса должно быть корректным JSON" };
                }
                else
                {
                    // Наши сообщения из атрибутов DTO, имя поля в camelCase, как в JSON
                    var field = char.ToLowerInvariant(key[0]) + key[1..];
                    errors[field] = entry.Errors.Select(e => e.ErrorMessage).ToArray();
                }
            }

            // Если тип поля неверный, общее «тело запроса» не дублируем
            if (errors.Count > 1) errors.Remove("body");

            var problem = new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Проверьте поля"
            };
            return new BadRequestObjectResult(problem);
        };
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Ошибки одним видом JSON: стандартный ProblemDetails
builder.Services.AddProblemDetails();

// Учебный сбой: секция "Training" (включается только в appsettings.Development.json)
builder.Services.Configure<TrainingOptions>(builder.Configuration.GetSection("Training"));

// ЛР10: PostgreSQL через EF Core. Строка подключения — ключ ConnectionStrings:Default.
// Настоящее значение (с паролем) лежит в user-secrets, не в Git. См. README.
var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

// Сервисы — scoped: на каждый запрос свой AppDbContext.
// Регистрирую TicketService в DI, чтобы контроллер не делал new.
builder.Services.AddScoped<TicketService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// ЛР11: вход через HTTP cookie (один способ, без JWT)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "lab_access_auth";
        options.Cookie.HttpOnly = true;                 // JavaScript не читает cookie
        options.Cookie.SameSite = SameSiteMode.Lax;     // localhost:5173 и localhost:5000 — один сайт
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        // API, а не сайт: вместо редиректа на страницу входа отвечаем кодом
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;   // не вошёл
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;      // вошёл, но нельзя
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();

// ЛР12: CORS. Ответы API может читать только клиент Vue с http://localhost:5173 (не "*").
// AllowCredentials — чтобы браузер присылал cookie входа.
var frontendOrigin = builder.Configuration["Frontend:Origin"] ?? "http://localhost:5173";
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy => policy
        .WithOrigins(frontendOrigin)
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
});

var app = builder.Build();

if (string.IsNullOrWhiteSpace(connectionString))
{
    app.Logger.LogWarning("Строка подключения ConnectionStrings:Default не задана. " +
        "Задайте её через dotnet user-secrets (см. README), иначе запросы к заявкам упадут.");
}

// Любое необработанное исключение -> безопасный 500 ProblemDetails без stack trace
app.UseExceptionHandler();
// 401/403 без тела -> тоже ProblemDetails
app.UseStatusCodePages();

// Swagger только в режиме разработки
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

// Служебные адреса (Minimal API). Заявки — только через контроллеры.

// /health — только доступность процесса (liveness).
// Не принимает полей заявки и не доказывает, что создание заявки работает.
app.MapGet("/health", () => Results.Text("ok"))
   .WithName("Health")
   .WithTags("Service");

// /info — имя приложения и среда
app.MapGet("/info", (IWebHostEnvironment env) => Results.Ok(new
{
    name = "Система управления заявками на допуск в лабораторию",
    application = env.ApplicationName,
    environment = env.EnvironmentName
}))
   .WithName("Info")
   .WithTags("Service");

app.MapControllers();

app.Run();
