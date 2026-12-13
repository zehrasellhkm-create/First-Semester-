using LabAccess.Api.Dtos;
using LabAccess.Api.Models;
using LabAccess.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LabAccess.Api.Controllers;

// Тонкий контроллер: принял JSON, вызвал сервис, вернул код.
// [Authorize]: без входа любой запрос -> 401 (ЛР11).
// Роль проверяет атрибут (чужая роль -> 403), «твой ли объект» — сервис (-> 403).
[ApiController]
[Authorize]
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
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<AccessRequestResponse>>> GetAll()
    {
        return Ok(await _service.GetAllAsync(this.GetCurrentUser()));
    }

    // GET /api/access-requests/{id} -> 200, 403 или 404
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AccessRequestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccessRequestResponse>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id, this.GetCurrentUser());
        return result.Kind == ResultKind.Ok ? Ok(result.Value) : this.ToProblem(result);
    }

    // POST /api/access-requests -> 201 (id, number, status New), 400, 401, 403
    // Создаёт только студент (ЛР1)
    [HttpPost]
    [Authorize(Roles = UserRole.Student)]
    [ProducesResponseType(typeof(AccessRequestResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AccessRequestResponse>> Create([FromBody] CreateAccessRequestRequest dto)
    {
        try
        {
            var result = await _service.CreateAsync(dto, this.GetCurrentUser());
            if (result.Kind != ResultKind.Ok)
                return this.ToProblem(result);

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

    // PATCH /api/access-requests/{id}/assignee -> 200, 400, 401, 403, 404, 409
    // Назначает только заведующий лабораторией
    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = UserRole.Head)]
    [ProducesResponseType(typeof(AccessRequestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AccessRequestResponse>> Assign(int id, [FromBody] AssignRequest dto)
    {
        var result = await _service.AssignAsync(id, dto.AssigneeUserId!.Value);
        return result.Kind == ResultKind.Ok ? Ok(result.Value) : this.ToProblem(result);
    }

    // PATCH /api/access-requests/{id}/status -> 200, 400, 401, 403, 404, 409
    // Меняет только инженер, и только свою назначенную заявку (проверка в сервисе)
    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = UserRole.Engineer)]
    [ProducesResponseType(typeof(AccessRequestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AccessRequestResponse>> ChangeStatus(int id, [FromBody] ChangeStatusRequest dto)
    {
        var result = await _service.ChangeStatusAsync(id, dto.Status!, this.GetCurrentUser());
        return result.Kind == ResultKind.Ok ? Ok(result.Value) : this.ToProblem(result);
    }
}
