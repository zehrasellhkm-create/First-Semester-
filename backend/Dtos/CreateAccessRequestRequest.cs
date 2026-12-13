using System.ComponentModel.DataAnnotations;

namespace LabAccess.Api.Dtos;

// Вход создания: только поля, которые заполняет человек.
// Здесь НЕТ id, number, status и исполнителя — их задаёт сервер.
public class CreateAccessRequestRequest
{
    [Required(ErrorMessage = "title обязателен")]
    [StringLength(80, MinimumLength = 5, ErrorMessage = "title должен быть от 5 до 80 символов")]
    public string? Title { get; set; }

    [Required(ErrorMessage = "laboratoryId обязателен")]
    [Range(1, int.MaxValue, ErrorMessage = "laboratoryId должен быть целым числом больше нуля")]
    public int? LaboratoryId { get; set; }

    [Required(ErrorMessage = "description обязателен")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "description должен быть от 10 до 500 символов")]
    public string? Description { get; set; }
}
