namespace LabAccess.Api.Services;

// Настройки учебного режима (секция "Training" в appsettings).
// SimulateCreateFailure = true: POST после успешной валидации бросает исключение,
// чтобы показать строку лога и безопасный ответ 500. Включать только в Development.
public class TrainingOptions
{
    public bool SimulateCreateFailure { get; set; }
}
