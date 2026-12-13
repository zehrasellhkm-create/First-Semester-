using System.ComponentModel.DataAnnotations;

namespace LabAccess.Api.Dtos;

// Тело PATCH /api/access-requests/{id}/assignee
public class AssignRequest
{
    [Required(ErrorMessage = "assigneeUserId обязателен")]
    [Range(1, int.MaxValue, ErrorMessage = "assigneeUserId должен быть целым числом больше нуля")]
    public int? AssigneeUserId { get; set; }
}
