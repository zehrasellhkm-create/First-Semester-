namespace LabAccess.Api.Models;

// Заявка на допуск в лабораторию (главная сущность, то, что храним).
// Поля как в docs/data-model.md.
public class AccessRequest
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int LaboratoryId { get; set; }
    public string Status { get; set; } = AccessRequestStatus.New;
    public int? CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }
}

// Четыре статуса, написаны одинаково везде
public static class AccessRequestStatus
{
    public const string New = "New";
    public const string InProgress = "InProgress";
    public const string Closed = "Closed";
    public const string Cancelled = "Cancelled";

    public static readonly string[] All = { New, InProgress, Closed, Cancelled };
}
