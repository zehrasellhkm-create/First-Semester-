using System.ComponentModel.DataAnnotations;

namespace LabAccess.Api.Dtos;

// Тело POST /api/auth/login
public class LoginRequest
{
    [Required(ErrorMessage = "login обязателен")]
    public string? Login { get; set; }

    [Required(ErrorMessage = "password обязателен")]
    public string? Password { get; set; }
}

// Кто вошёл (без пароля и hash)
public class CurrentUserResponse
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Role { get; set; } = "";
}

// Элемент справочника: лаборатория или инженер для выпадающего списка
public class LookupItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}
