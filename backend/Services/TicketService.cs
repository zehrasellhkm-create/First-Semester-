using LabAccess.Api.Data;
using LabAccess.Api.Dtos;
using LabAccess.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;

namespace LabAccess.Api.Services;

// Сервис хранит правила процесса: что можно сделать с заявкой и что записать.
// ЛР10: данные не в List<>, а в PostgreSQL через EF Core (AppDbContext).
// ЛР11: проверка «этот объект твой?» (403) тоже здесь.
public class TicketService
{
    private readonly AppDbContext _db;
    private readonly TrainingOptions _training;

    public TicketService(AppDbContext db, IOptions<TrainingOptions> training)
    {
        _db = db;
        _training = training.Value;
    }

    // Список: студент видит свои заявки, инженер — назначенные ему, заведующий — все (ФТ-2, ФТ-3, ФТ-5)
    public async Task<IReadOnlyList<AccessRequestResponse>> GetAllAsync(CurrentUser user)
    {
        var query = _db.AccessRequests.AsNoTracking();

        if (user.Role == UserRole.Student)
            query = query.Where(x => x.CreatedByUserId == user.Id);
        else if (user.Role == UserRole.Engineer)
            query = query.Where(x => x.AssigneeUserId == user.Id);
        // LINQ: query.Where(x => x.AssigneeUserId == 3)
        // SQL:  SELECT ... FROM access_requests WHERE assignee_user_id = 3

        var items = await query.OrderByDescending(x => x.CreatedAt).ToListAsync();
        return items.Select(AccessRequestResponse.From).ToList();
    }

    public async Task<ServiceResult<AccessRequestResponse>> GetByIdAsync(int id, CurrentUser user)
    {
        var item = await _db.AccessRequests.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return ServiceResult<AccessRequestResponse>.NotFound($"Заявка {id} не найдена");

        if (!CanSee(item, user))
            return ServiceResult<AccessRequestResponse>.Forbidden("Это не ваша заявка");

        return ServiceResult<AccessRequestResponse>.Ok(AccessRequestResponse.From(item));
    }

    public async Task<ServiceResult<AccessRequestResponse>> CreateAsync(CreateAccessRequestRequest dto, CurrentUser user)
    {
        // Длину проверяем после trim: "    abc    " — это тоже короткая тема
        var title = dto.Title!.Trim();
        var description = dto.Description!.Trim();
        if (title.Length < 5 || title.Length > 80)
            return ServiceResult<AccessRequestResponse>.Invalid("title должен быть от 5 до 80 символов");
        if (description.Length < 10 || description.Length > 500)
            return ServiceResult<AccessRequestResponse>.Invalid("description должен быть от 10 до 500 символов");

        var laboratoryId = dto.LaboratoryId!.Value;
        if (!await _db.Laboratories.AnyAsync(x => x.Id == laboratoryId))
            return ServiceResult<AccessRequestResponse>.Invalid($"Лаборатории с id {laboratoryId} нет");

        // Учебный сбой для скрина лога (только Development, флаг в appsettings.Development.json)
        if (_training.SimulateCreateFailure)
            throw new InvalidOperationException("Учебный сбой после успешной валидации");

        var item = new AccessRequest
        {
            // Номер зависит от id, а id выдаёт база. Сначала временный уникальный номер
            // (ровно 20 символов — помещается в varchar(20)), после сохранения — ДОП-<100 + id>.
            Number = "tmp-" + Guid.NewGuid().ToString("N")[..16],
            Title = title,
            Description = description,
            LaboratoryId = laboratoryId,
            StatusId = StatusIds.New,           // всегда New, клиент статус не задаёт
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = user.Id,          // создатель — тот, кто вошёл
            AssigneeUserId = null               // исполнителя при создании нет
        };

        try
        {
            _db.AccessRequests.Add(item);
            await _db.SaveChangesAsync();

            item.Number = $"ДОП-{100 + item.Id}";
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Номер повторился (UNIQUE) — это конфликт, а не необработанная ошибка 500.
            // Любая другая ошибка базы не маскируется под 409: она уходит в лог и даёт безопасный 500.
            return ServiceResult<AccessRequestResponse>.Conflict("Заявка с таким номером уже существует");
        }

        return ServiceResult<AccessRequestResponse>.Ok(AccessRequestResponse.From(item));
    }

    // Назначение исполнителя (делает заведующий). Статус НЕ меняет (ФТ-4).
    public async Task<ServiceResult<AccessRequestResponse>> AssignAsync(int id, int assigneeUserId)
    {
        var item = await _db.AccessRequests.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return ServiceResult<AccessRequestResponse>.NotFound($"Заявка {id} не найдена");

        var assignee = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == assigneeUserId);
        if (assignee == null)
            return ServiceResult<AccessRequestResponse>.NotFound($"Пользователь {assigneeUserId} не найден");
        if (assignee.RoleId != RoleIds.Engineer)
            return ServiceResult<AccessRequestResponse>.Conflict("Исполнителем можно назначить только инженера");

        if (item.StatusId is StatusIds.Closed or StatusIds.Cancelled)
            return ServiceResult<AccessRequestResponse>.Conflict(
                "Нельзя назначить исполнителя: заявка уже закрыта или отменена");

        item.AssigneeUserId = assigneeUserId;
        await _db.SaveChangesAsync();
        return ServiceResult<AccessRequestResponse>.Ok(AccessRequestResponse.From(item));
    }

    // Смена статуса (делает инженер). Правила процесса (ФТ-6..ФТ-9) — здесь, в одном месте.
    public async Task<ServiceResult<AccessRequestResponse>> ChangeStatusAsync(int id, string newStatus, CurrentUser user)
    {
        if (!AccessRequestStatus.All.Contains(newStatus))
            return ServiceResult<AccessRequestResponse>.Invalid(
                "status должен быть одним из: New, InProgress, Closed, Cancelled");

        var item = await _db.AccessRequests.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return ServiceResult<AccessRequestResponse>.NotFound($"Заявка {id} не найдена");

        // Нельзя менять статус, пока исполнитель не назначен — правило процесса, 409
        if (item.AssigneeUserId == null)
            return ServiceResult<AccessRequestResponse>.Conflict("Нельзя менять статус: исполнитель не назначен");

        // Проверка чужого id: исполнитель этой строки == текущий пользователь, иначе 403 (ФТ-9)
        if (item.AssigneeUserId != user.Id)
            return ServiceResult<AccessRequestResponse>.Forbidden("Статус может менять только назначенный исполнитель");

        var currentStatus = Lookup.StatusCode(item.StatusId);
        if (!IsAllowedTransition(currentStatus, newStatus))
            return ServiceResult<AccessRequestResponse>.Conflict($"Переход {currentStatus} → {newStatus} запрещён");

        item.StatusId = Lookup.StatusId(newStatus);
        await _db.SaveChangesAsync();
        return ServiceResult<AccessRequestResponse>.Ok(AccessRequestResponse.From(item));
    }

    // Таблица переходов (docs/lab-01-requirements.md, ФТ-6, ФТ-7, ФТ-8)
    private static bool IsAllowedTransition(string from, string to) => (from, to) switch
    {
        (AccessRequestStatus.New, AccessRequestStatus.InProgress) => true,
        (AccessRequestStatus.InProgress, AccessRequestStatus.Closed) => true,
        (AccessRequestStatus.New, AccessRequestStatus.Cancelled) => true,
        (AccessRequestStatus.InProgress, AccessRequestStatus.Cancelled) => true,
        _ => false
    };

    private static bool CanSee(AccessRequest item, CurrentUser user) => user.Role switch
    {
        UserRole.Head => true,
        UserRole.Student => item.CreatedByUserId == user.Id,
        UserRole.Engineer => item.AssigneeUserId == user.Id,
        _ => false
    };
}
