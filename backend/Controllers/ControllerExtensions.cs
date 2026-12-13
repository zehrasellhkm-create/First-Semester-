using System.Security.Claims;
using LabAccess.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LabAccess.Api.Controllers;

public static class ControllerExtensions
{
    // id и роль того, кто вошёл (из cookie)
    public static CurrentUser GetCurrentUser(this ControllerBase controller)
    {
        var id = int.Parse(controller.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = controller.User.FindFirstValue(ClaimTypes.Role) ?? "";
        return new CurrentUser(id, role);
    }

    // Один вид ошибок: стандартный ProblemDetails
    public static ActionResult ToProblem<T>(this ControllerBase controller, ServiceResult<T> result) => result.Kind switch
    {
        ResultKind.Invalid => controller.Problem(statusCode: 400, title: "Проверьте поля", detail: result.Error),
        ResultKind.Forbidden => controller.Problem(statusCode: 403, title: "Нет доступа", detail: result.Error),
        ResultKind.NotFound => controller.Problem(statusCode: 404, title: "Не найдено", detail: result.Error),
        ResultKind.Conflict => controller.Problem(statusCode: 409, title: "Действие противоречит правилам процесса", detail: result.Error),
        _ => controller.Problem(statusCode: 500, title: "Не удалось обработать запрос")
    };
}
