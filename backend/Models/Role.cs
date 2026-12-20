namespace LabAccess.Api.Models;

// Справочник ролей (таблица roles). Code — английский код, как в API и в cookie входа.
public class Role
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
}
