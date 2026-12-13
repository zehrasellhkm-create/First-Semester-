using LabAccess.Api.Data;
using LabAccess.Api.Dtos;
using LabAccess.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LabAccess.Api.Services;

// Сервис хранит правила процесса: что можно сделать с заявкой и что записать.
// ЛР10: данные не в List<>, а в PostgreSQL через EF Core (AppDbContext).
// Кто вызывает — пока заголовок X-User-Id (настоящий вход в ЛР11).
public class TicketService
{
    // До ЛР11 нет входа: если X-User-Id не передали, создателем считаем учебного студента (users.id = 1)
    private const int DefaultCreatorId = 1;

    private readonly AppDbContext _db;
    private readonly TrainingOptions _training;

    public TicketService(AppDbContext db, IOptions<TrainingOptions> training)
    {
        _db = db;
        _training = training.Value;
    }

    public async Task<IReadOnlyList<AccessRequestResponse>> GetAllAsync()
    {
        // LINQ: _db.AccessRequests.OrderByDescending(x => x.CreatedAt)
        // SQL:  SELECT ... FROM access_requests ORDER BY created_at DESC
        var items = await _db.AccessRequests.AsNoTracking().OrderByDescending(x => x.CreatedAt).ToListAsync();
        return items.Select(AccessRequestResponse.From).ToList();
    }

    public async Task<AccessRequestResponse?> GetByIdAsync(int id)
    {
        var item = await _db.AccessRequests.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return item == null ? null : AccessRequestResponse.From(item);
    }

    public async Task<ServiceResult<AccessRequestResponse>> CreateAsync(CreateAccessRequestRequest dto, int? currentUserId)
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

        var creatorId = currentUserId ?? DefaultCreatorId;
        if (!await _db.Users.AnyAsync(x => x.Id == creatorId))
            return ServiceResult<AccessRequestResponse>.Invalid($"Пользователя с id {creatorId} нет");

        // Учебный сбой для скрина лога (только Development, флаг в appsettings.Development.json)
        if (_training.SimulateCreateFailure)
            throw new InvalidOperationException("Учебный сбой после успешной валидации");

        var item = new AccessRequest
        {
            // Номер зависит от id, а id выдаёт база. Сначала временный уникальный номер,
            // после сохранения — человеческий ДОП-<100 + id>.
            Number = "tmp-" + Guid.NewGuid().ToString("N"),
            Title = title,
            Description = description,
            LaboratoryId = laboratoryId,
            Status = AccessRequestStatus.New,   // всегда New, клиент статус не задаёт
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = creatorId,
            AssigneeUserId = null               // исполнителя при создании нет
        };

        try
        {
            _db.AccessRequests.Add(item);
            await _db.SaveChangesAsync();

            item.Number = $"ДОП-{100 + item.Id}";
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Номер повторился (UNIQUE) — это конфликт, а не необработанная ошибка 500
            return ServiceResult<AccessRequestResponse>.Conflict("Заявка с таким номером уже существует");
        }

        return ServiceResult<AccessRequestResponse>.Ok(AccessRequestResponse.From(item));
    }

    // Назначение исполнителя. Статус НЕ меняет (ФТ-4).
    public async Task<ServiceResult<AccessRequestResponse>> AssignAsync(int id, int assigneeUserId)
    {
        var item = await _db.AccessRequests.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return ServiceResult<AccessRequestResponse>.NotFound($"Заявка {id} не найдена");

        var assignee = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == assigneeUserId);
        if (assignee == null)
            return ServiceResult<AccessRequestResponse>.NotFound($"Пользователь {assigneeUserId} не найден");
        if (assignee.Role != UserRole.Engineer)
            return ServiceResult<AccessRequestResponse>.Conflict("Исполнителем можно назначить только инженера");

        if (item.Status is AccessRequestStatus.Closed or AccessRequestStatus.Cancelled)
            return ServiceResult<AccessRequestResponse>.Conflict(
                "Нельзя назначить исполнителя: заявка уже закрыта или отменена");

        item.AssigneeUserId = assigneeUserId;
        await _db.SaveChangesAsync();
        return ServiceResult<AccessRequestResponse>.Ok(AccessRequestResponse.From(item));
    }

    // Смена статуса. Правила процесса (ФТ-6..ФТ-9) — здесь, в одном месте.
    public async Task<ServiceResult<AccessRequestResponse>> ChangeStatusAsync(int id, string newStatus, int? currentUserId)
    {
        if (!AccessRequestStatus.All.Contains(newStatus))
            return ServiceResult<AccessRequestResponse>.Invalid(
                "status должен быть одним из: New, InProgress, Closed, Cancelled");

        var item = await _db.AccessRequests.FirstOrDefaultAsync(x => x.Id == id);
        if (item == null)
            return ServiceResult<AccessRequestResponse>.NotFound($"Заявка {id} не найдена");

        if (item.AssigneeUserId == null)
            return ServiceResult<AccessRequestResponse>.Conflict("Нельзя менять статус: исполнитель не назначен");

        // Статус меняет только назначенный инженер (X-User-Id = assigneeUserId).
        // Чужой переход пока 409 (403 появится вместе со входом в ЛР11).
        if (currentUserId != item.AssigneeUserId)
            return ServiceResult<AccessRequestResponse>.Conflict("Статус может менять только назначенный исполнитель");

        if (!IsAllowedTransition(item.Status, newStatus))
            return ServiceResult<AccessRequestResponse>.Conflict($"Переход {item.Status} → {newStatus} запрещён");

        item.Status = newStatus;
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
}
