using LabAccess.Api.Models;
using LabAccess.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LabAccess.Api.Controllers;

// Тонкий контроллер: принял запрос, вызвал сервис, вернул код.
// ЛР7: один тестовый GET. POST и остальные операции — ЛР8.
[ApiController]
[Route("api/access-requests")]
public class TicketsController : ControllerBase
{
    private readonly TicketService _service;

    // Регистрирую TicketService в DI, чтобы контроллер не делал new
    public TicketsController(TicketService service)
    {
        _service = service;
    }

    // GET /api/access-requests -> 200 и массив (пока пустой [])
    [HttpGet]
    public ActionResult<IEnumerable<AccessRequest>> GetAll()
    {
        return Ok(_service.GetAll());
    }
}
