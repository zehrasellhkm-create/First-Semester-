namespace LabAccess.Api.Models;

// Заявка на допуск в лабораторию (главная сущность).
// Поля как в docs/data-model.md; операции с заявками появятся в ЛР8.
public class AccessRequest
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int LaboratoryId { get; set; }
    public string Status { get; set; } = "New";
}
