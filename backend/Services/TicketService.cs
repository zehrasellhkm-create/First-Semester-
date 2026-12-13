using LabAccess.Api.Data;
using LabAccess.Api.Models;

namespace LabAccess.Api.Services;

// Сервис: правила «можно ли» и «что записать».
// Сегодня (ЛР7) это заготовка: только чтение списка. Создание заявки — ЛР8.
public class TicketService
{
    private readonly InMemoryStore _store;

    // Хранилище приходит через DI, сервис не делает new
    public TicketService(InMemoryStore store)
    {
        _store = store;
    }

    public IReadOnlyList<AccessRequest> GetAll()
    {
        return _store.AccessRequests.ToList();
    }
}
