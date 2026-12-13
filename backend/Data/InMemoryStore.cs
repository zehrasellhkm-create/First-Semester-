using LabAccess.Api.Models;

namespace LabAccess.Api.Data;

// Учебное хранилище: обычный список в памяти процесса.
// Данные заявок пока в памяти, после перезапуска (Ctrl+C и dotnet run) пропадут.
// На ЛР10 здесь будет работа с PostgreSQL.
public class InMemoryStore
{
    public List<AccessRequest> AccessRequests { get; } = new();
}
