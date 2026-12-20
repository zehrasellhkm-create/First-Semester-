using LabAccess.Api.Models;

namespace LabAccess.Api.Dtos;

// Ответ для чтения (один вид для списка, одной записи, создания и PATCH).
// JSON тот же, что в ЛР8, плюс createdAt.
public class AccessRequestResponse
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public string Title { get; set; } = "";
    public int LaboratoryId { get; set; }
    public string Description { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public int? CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }

    public static AccessRequestResponse From(AccessRequest item) => new()
    {
        Id = item.Id,
        Number = item.Number,
        Title = item.Title,
        LaboratoryId = item.LaboratoryId,
        Description = item.Description,
        Status = Lookup.StatusCode(item.StatusId),   // код из справочника statuses
        CreatedAt = item.CreatedAt,
        CreatedByUserId = item.CreatedByUserId,
        AssigneeUserId = item.AssigneeUserId
    };
}
