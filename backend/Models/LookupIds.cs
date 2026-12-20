namespace LabAccess.Api.Models;

// id строк справочников. Совпадают с db/seed.sql и с HasData в AppDbContext.
public static class RoleIds
{
    public const int Student = 1;
    public const int Head = 2;
    public const int Engineer = 3;
}

public static class StatusIds
{
    public const int New = 1;
    public const int InProgress = 2;
    public const int Closed = 3;
    public const int Cancelled = 4;
}

// Перевод «код ↔ id» для справочников. API и cookie работают с кодами (New, Engineer),
// в таблицах хранятся status_id и role_id.
public static class Lookup
{
    private static readonly Dictionary<int, string> StatusCodeById = new()
    {
        [StatusIds.New] = AccessRequestStatus.New,
        [StatusIds.InProgress] = AccessRequestStatus.InProgress,
        [StatusIds.Closed] = AccessRequestStatus.Closed,
        [StatusIds.Cancelled] = AccessRequestStatus.Cancelled
    };

    private static readonly Dictionary<int, string> RoleCodeById = new()
    {
        [RoleIds.Student] = UserRole.Student,
        [RoleIds.Head] = UserRole.Head,
        [RoleIds.Engineer] = UserRole.Engineer
    };

    public static string StatusCode(int statusId) => StatusCodeById[statusId];

    public static int StatusId(string code) => StatusCodeById.First(x => x.Value == code).Key;

    public static string RoleCode(int roleId) => RoleCodeById[roleId];
}
