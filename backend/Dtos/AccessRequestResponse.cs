using LabAccess.Api.Models;

namespace LabAccess.Api.Dtos;

// Ответ для чтения (один вид для списка, одной записи, создания и PATCH)
public class AccessRequestResponse
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public string Title { get; set; } = "";
    public int LaboratoryId { get; set; }
    public string Description { get; set; } = "";
    public string Status { get; set; } = "";
    public int? CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }

    public static AccessRequestResponse From(AccessRequest item) => new()
    {
        Id = item.Id,
        Number = item.Number,
        Title = item.Title,
        LaboratoryId = item.LaboratoryId,
        Description = item.Description,
        Status = item.Status,
        CreatedByUserId = item.CreatedByUserId,
        AssigneeUserId = item.AssigneeUserId
    };
}
