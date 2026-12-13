namespace LabAccess.Api.Models;

// Заявка на допуск в лабораторию (главная сущность).
// Таблица access_requests, столбцы как в db/schema.sql (соответствие имён — в Data/AppDbContext.cs).
public class AccessRequest
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int LaboratoryId { get; set; }
    public string Status { get; set; } = AccessRequestStatus.New;
    public DateTime CreatedAt { get; set; }          // UTC, в базе timestamptz
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }         // NULL: исполнитель ещё не назначен
}

// Четыре статуса, написаны одинаково везде (C#, JSON, CHECK в PostgreSQL)
public static class AccessRequestStatus
{
    public const string New = "New";
    public const string InProgress = "InProgress";
    public const string Closed = "Closed";
    public const string Cancelled = "Cancelled";

    public static readonly string[] All = { New, InProgress, Closed, Cancelled };
}
