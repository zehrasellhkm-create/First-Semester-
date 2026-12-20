namespace LabAccess.Api.Models;

// Справочник статусов заявки (таблица statuses). Code — английский код, как в JSON API.
public class Status
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
}
