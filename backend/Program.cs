using LabAccess.Api.Data;
using LabAccess.Api.Services;
using Microsoft.AspNetCore.Mvc;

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

// Ошибки одним видом JSON: стандартный ProblemDetails
builder.Services.AddProblemDetails();

// Учебный сбой: секция "Training" (включается только в appsettings.Development.json)
builder.Services.Configure<TrainingOptions>(builder.Configuration.GetSection("Training"));

// DI: один общий список в памяти на всё приложение (singleton),
// все запросы видят одни и те же данные.
builder.Services.AddSingleton<InMemoryStore>();
// Регистрирую TicketService, чтобы контроллер не делал new
builder.Services.AddSingleton<TicketService>();

var app = builder.Build();

// Любое необработанное исключение -> безопасный 500 ProblemDetails без stack trace
// (в том числе в Development, чтобы клиент никогда не видел стек)
app.UseExceptionHandler();
app.UseStatusCodePages();

// Swagger только в режиме разработки
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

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
