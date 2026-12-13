using System.ComponentModel.DataAnnotations;

namespace LabAccess.Api.Dtos;

// Тело PATCH /api/access-requests/{id}/status
public class ChangeStatusRequest
{
    [Required(ErrorMessage = "status обязателен")]
    public string? Status { get; set; }
}
