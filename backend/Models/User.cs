namespace LabAccess.Api.Models;

// Пользователь (таблица users). Пароль хранится только как hash (ЛР11).
public class User
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string FullName { get; set; } = "";
    public int RoleId { get; set; }                  // FK → roles (Issue 9.3)
    public string PasswordHash { get; set; } = "";
}

// Коды ролей из ЛР1 (roles.code): студент создаёт, заведующий назначает, инженер меняет статус
public static class UserRole
{
    public const string Student = "Student";
    public const string Head = "Head";
    public const string Engineer = "Engineer";
}
