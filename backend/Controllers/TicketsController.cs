using LabAccess.Api.Dtos;
using LabAccess.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LabAccess.Api.Controllers;

// Тонкий контроллер: принял JSON, вызвал сервис, вернул код.
// ЛР10: методы асинхронные (сервис ходит в PostgreSQL), маршруты, JSON и коды как в ЛР8.
// Правил процесса здесь нет — они в TicketService.
// [ApiController]: некорректный DTO автоматически даёт 400 (ProblemDetails).
[ApiController]
[Route("api/access-requests")]
[Produces("application/json")]
public class TicketsController : ControllerBase
{
    private readonly TicketService _service;
    private readonly ILogger<TicketsController> _logger;

    public TicketsController(TicketService service, ILogger<TicketsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // GET /api/access-requests -> 200 и массив (пустой список — тоже 200 и [])
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AccessRequestResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AccessRequestResponse>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    // GET /api/access-requests/{id} -> 200 или 404
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AccessRequestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccessRequestResponse>> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        if (item == null)
            return Problem(statusCode: 404, title: "Не найдено", detail: $"Заявка {id} не найдена");
        return Ok(item);
    }

    // POST /api/access-requests -> 201 (id, number, status New) или 400
    [HttpPost]
    [ProducesResponseType(typeof(AccessRequestResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AccessRequestResponse>> Create(
        [FromBody] CreateAccessRequestRequest dto,
        [FromHeader(Name = "X-User-Id")] int? userId)
    {
        try
        {
            var result = await _service.CreateAsync(dto, userId);
            if (result.Kind != ResultKind.Ok)
                return ToProblem(result);

            return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
        }
        catch (Exception ex)
        {
            // Разработчику: одна понятная строка (операция, laboratoryId, тип ошибки), без тела запроса.
            _logger.LogError("CreateAccessRequest failed; laboratoryId={LaboratoryId}; error={ErrorType}",
                dto.LaboratoryId, ex.GetType().Name);
            // Клиенту: безопасный ProblemDetails без stack trace и путей
            return Problem(statusCode: 500, title: "Не удалось обработать запрос");
        }
    }

    // PATCH /api/access-requests/{id}/assignee -> 200, 400, 404, 409
    [HttpPatch("{id:int}/assignee")]
    [ProducesResponseType(typeof(AccessRequestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AccessRequestResponse>> Assign(int id, [FromBody] AssignRequest dto)
    {
        var result = await _service.AssignAsync(id, dto.AssigneeUserId!.Value);
        return result.Kind == ResultKind.Ok ? Ok(result.Value) : ToProblem(result);
    }

    // PATCH /api/access-requests/{id}/status -> 200, 400, 404, 409
    // Кто вызывает — заголовок X-User-Id (настоящий вход появится в ЛР11)
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(AccessRequestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AccessRequestResponse>> ChangeStatus(
        int id,
        [FromBody] ChangeStatusRequest dto,
        [FromHeader(Name = "X-User-Id")] int? userId)
    {
        var result = await _service.ChangeStatusAsync(id, dto.Status!, userId);
        return result.Kind == ResultKind.Ok ? Ok(result.Value) : ToProblem(result);
    }

    // Один вид ошибок: стандартный ProblemDetails
    private ActionResult ToProblem<T>(ServiceResult<T> result) => result.Kind switch
    {
        ResultKind.Invalid => Problem(statusCode: 400, title: "Проверьте поля", detail: result.Error),
        ResultKind.NotFound => Problem(statusCode: 404, title: "Не найдено", detail: result.Error),
        ResultKind.Conflict => Problem(statusCode: 409, title: "Действие противоречит правилам процесса", detail: result.Error),
        _ => Problem(statusCode: 500, title: "Не удалось обработать запрос")
    };
}
