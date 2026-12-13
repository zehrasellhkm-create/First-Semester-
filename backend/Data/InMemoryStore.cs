using LabAccess.Api.Models;

namespace LabAccess.Api.Data;

// Учебное хранилище: список в памяти процесса и счётчик id.
// Данные заявок пока в памяти, после перезапуска (Ctrl+C и dotnet run) пропадут.
// На ЛР10 здесь будет работа с PostgreSQL.
public class InMemoryStore
{
    public List<AccessRequest> AccessRequests { get; } = new();

    // Один замок на всё хранилище: два одновременных POST не получат один id
    public object Sync { get; } = new();

    public int LastId { get; set; }
}
