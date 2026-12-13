using LabAccess.Api.Data;
using LabAccess.Api.Dtos;
using LabAccess.Api.Models;
using Microsoft.Extensions.Options;

namespace LabAccess.Api.Services;

// Сервис хранит правила процесса: что можно сделать с заявкой и что записать.
// Контроллер только принимает HTTP и переводит результат в код ответа.
public class TicketService
{
    private readonly InMemoryStore _store;
    private readonly TrainingOptions _training;

    public TicketService(InMemoryStore store, IOptions<TrainingOptions> training)
    {
        _store = store;
        _training = training.Value;
    }

    public IReadOnlyList<AccessRequestResponse> GetAll()
    {
        lock (_store.Sync)
        {
            return _store.AccessRequests.Select(AccessRequestResponse.From).ToList();
        }
    }

    public AccessRequestResponse? GetById(int id)
    {
        lock (_store.Sync)
        {
            var item = Find(id);
            return item == null ? null : AccessRequestResponse.From(item);
        }
    }

    public ServiceResult<AccessRequestResponse> Create(CreateAccessRequestRequest dto, int? currentUserId)
    {
        // Длину проверяем после trim: "    abc    " — это тоже короткая тема
        var title = dto.Title!.Trim();
        var description = dto.Description!.Trim();
        if (title.Length < 5 || title.Length > 80)
            return ServiceResult<AccessRequestResponse>.Invalid("title должен быть от 5 до 80 символов");
        if (description.Length < 10 || description.Length > 500)
            return ServiceResult<AccessRequestResponse>.Invalid("description должен быть от 10 до 500 символов");

        // Учебный сбой для скрина лога (только Development, флаг в appsettings.Development.json)
        if (_training.SimulateCreateFailure)
            throw new InvalidOperationException("Учебный сбой после успешной валидации");

        lock (_store.Sync)
        {
            var id = ++_store.LastId;
            var item = new AccessRequest
            {
                Id = id,
                Number = $"ДОП-{100 + id}",
                Title = title,
                Description = description,
                LaboratoryId = dto.LaboratoryId!.Value,
                Status = AccessRequestStatus.New,   // всегда New, клиент статус не задаёт
                CreatedByUserId = currentUserId,
                AssigneeUserId = null               // исполнителя при создании нет
            };
            _store.AccessRequests.Add(item);
            return ServiceResult<AccessRequestResponse>.Ok(AccessRequestResponse.From(item));
        }
    }

    // Назначение исполнителя. Статус НЕ меняет (ФТ-4).
    public ServiceResult<AccessRequestResponse> Assign(int id, int assigneeUserId)
    {
        lock (_store.Sync)
        {
            var item = Find(id);
            if (item == null)
                return ServiceResult<AccessRequestResponse>.NotFound($"Заявка {id} не найдена");

            if (item.Status is AccessRequestStatus.Closed or AccessRequestStatus.Cancelled)
                return ServiceResult<AccessRequestResponse>.Conflict(
                    "Нельзя назначить исполнителя: заявка уже закрыта или отменена");

            item.AssigneeUserId = assigneeUserId;
            return ServiceResult<AccessRequestResponse>.Ok(AccessRequestResponse.From(item));
        }
    }

    // Смена статуса. Правила процесса (ФТ-6..ФТ-9) — здесь, в одном месте.
    public ServiceResult<AccessRequestResponse> ChangeStatus(int id, string newStatus, int? currentUserId)
    {
        if (!AccessRequestStatus.All.Contains(newStatus))
            return ServiceResult<AccessRequestResponse>.Invalid(
                "status должен быть одним из: New, InProgress, Closed, Cancelled");

        lock (_store.Sync)
        {
            var item = Find(id);
            if (item == null)
                return ServiceResult<AccessRequestResponse>.NotFound($"Заявка {id} не найдена");

            // Нельзя менять статус, пока исполнитель не назначен
            if (item.AssigneeUserId == null)
                return ServiceResult<AccessRequestResponse>.Conflict(
                    "Нельзя менять статус: исполнитель не назначен");

            // Статус меняет только назначенный инженер (X-User-Id = assigneeUserId).
            // Чужой переход — тоже 409 (403 появится вместе со входом в ЛР11).
            if (currentUserId != item.AssigneeUserId)
                return ServiceResult<AccessRequestResponse>.Conflict(
                    "Статус может менять только назначенный исполнитель");

            if (!IsAllowedTransition(item.Status, newStatus))
                return ServiceResult<AccessRequestResponse>.Conflict(
                    $"Переход {item.Status} → {newStatus} запрещён");

            item.Status = newStatus;
            return ServiceResult<AccessRequestResponse>.Ok(AccessRequestResponse.From(item));
        }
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

    private AccessRequest? Find(int id) => _store.AccessRequests.FirstOrDefault(x => x.Id == id);
}
