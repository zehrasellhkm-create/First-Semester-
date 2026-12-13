using LabAccess.Api.Data;
using LabAccess.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI: один общий список в памяти на всё приложение (singleton),
// все запросы видят одни и те же данные.
builder.Services.AddSingleton<InMemoryStore>();
// Регистрирую TicketService, чтобы контроллер не делал new
builder.Services.AddSingleton<TicketService>();

var app = builder.Build();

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
