namespace LabAccess.Api.Services;

// Итог операции сервиса. Контроллер переводит его в HTTP-код.
public enum ResultKind
{
    Ok,         // 200 / 201
    Invalid,    // 400: поля не прошли проверку
    Forbidden,  // 403: вошёл, но объект не твой (ЛР11)
    NotFound,   // 404: нет записи с таким id
    Conflict    // 409: действие противоречит правилам процесса
}

public record ServiceResult<T>(ResultKind Kind, T? Value, string? Error)
{
    public static ServiceResult<T> Ok(T value) => new(ResultKind.Ok, value, null);
    public static ServiceResult<T> Invalid(string error) => new(ResultKind.Invalid, default, error);
    public static ServiceResult<T> Forbidden(string error) => new(ResultKind.Forbidden, default, error);
    public static ServiceResult<T> NotFound(string error) => new(ResultKind.NotFound, default, error);
    public static ServiceResult<T> Conflict(string error) => new(ResultKind.Conflict, default, error);
}
