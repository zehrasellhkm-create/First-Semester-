namespace LabAccess.Api.Services;

// Кто вызывает: id и роль из cookie входа (ЛР11)
public record CurrentUser(int Id, string Role);
