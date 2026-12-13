# Отчёт по лабораторной работе № 10

| Поле | Значение |
|---|---|
| Дисциплина | Б1.В.ДЭ.01.02.02 · РИС и Web |
| Студент | Хаким Зохра Салсабиль |
| Группа | ТРИС-2-23 |
| Дата | 14.12.2026 |
| № ЛР | 10 |
| Тема работы | API и PostgreSQL (EF Core) |
| Тема проекта | Система управления заявками на допуск в лабораторию |

## 1. Цель

Тот же API, что в ЛР8, но заявки хранятся в PostgreSQL через EF Core. Создали заявку → перезапустили API → заявка на месте. Строка подключения не в Git.

## 2. Что сделали

- Пакеты `Npgsql.EntityFrameworkCore.PostgreSQL` и `Microsoft.EntityFrameworkCore.Design` 8.0.11 (`backend/LabAccess.Api.csproj`), инструмент `dotnet-ef`.
- `backend/Data/AppDbContext.cs`: `DbSet` для `AccessRequests`, `Laboratories`, `Users`; имена таблиц и столбцов, FK, CHECK и индексы заданы явно, как в `db/schema.sql`.
- `backend/Models/`: `AccessRequest`, `Laboratory`, `User`.
- `TicketService` переведён со списка в памяти на `AppDbContext` (`Data/InMemoryStore.cs` удалён). Контроллер почти не менялся.
- Миграция `InitialCreate` в `backend/Migrations/`, применена `dotnet ef database update`.
- Строка подключения — `dotnet user-secrets` (ключ `ConnectionStrings:Default`), в `appsettings.json` пусто.
- Повтор номера (`number UNIQUE`) → 409, а не 500.
- Кто вызывает — пока заголовок `X-User-Id` (без него создателем считается учебный студент `id = 1`); вход появится в ЛР11.

Соответствие имён C# ↔ PostgreSQL:

| C# | PostgreSQL |
|---|---|
| `AccessRequest` | `access_requests` |
| `Id` | `id` |
| `LaboratoryId` | `laboratory_id` |
| `CreatedAt` | `created_at` (timestamptz) |
| `CreatedByUserId` | `created_by_user_id` |
| `AssigneeUserId` | `assignee_user_id` |
| `User.PasswordHash` | `users.password_hash` |

Пара LINQ / SQL (из `TicketService.GetByIdAsync` и `GetAllAsync`):

```csharp
_db.AccessRequests.FirstOrDefaultAsync(x => x.Id == id)
_db.AccessRequests.OrderByDescending(x => x.CreatedAt)
```

```sql
SELECT * FROM access_requests WHERE id = 17 LIMIT 1;
SELECT * FROM access_requests ORDER BY created_at DESC;
```

## 3. Доказательство успеха: рестарт-тест

Стенд: PostgreSQL 18 (порт 5434), база `lab_access`, миграция `20261213210035_InitialCreate` применена (`dotnet ef database update` → Done).

| Шаг | Факт |
|---|---|
| POST через экран Vue (вошёл `student`) → 201 | id = 1, number = ДОП-101, title = «Допуск к стенду по микроконтроллерам» |
| Ctrl+C, снова `dotnet run` | «Application is shutting down…», затем «Now listening on: http://localhost:5000» |
| Список после рестарта (обновили страницу) | та же заявка: id = 1, ДОП-101, статус InProgress |
| `SELECT id, number, title, status FROM access_requests WHERE id = 1;` (pgAdmin, база `lab_access`) | 1, ДОП-101, «Допуск к стенду по микроконтроллерам» |

Скрин: ответ GET после рестарта и строка SELECT.

## 4. Доказательство отказа

| Отказ | Ожидание | Факт |
|---|---|---|
| `GET /api/access-requests/999999` | 404 | |
| `git grep -i password` | только учебный `Passw0rd!` и пустые примеры, нет пароля PostgreSQL | |

## 5. Что осталось на следующую работу

- Вход и права: 401 без входа, 403 на чужую заявку (ЛР11).

## 6. Запуск

```
cd backend
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=lab_access;Username=postgres;Password=…"
dotnet ef database update
dotnet run
```

## Вопросы защиты

- **Чем миграция не schema.sql?** `schema.sql` — ручной скрипт для изучения SQL. Миграция генерируется из модели C# и приводит базу к модели; при изменении модели добавляется новая миграция, история изменений схемы хранится в Git.
- **Где лежит пароль?** В `dotnet user-secrets` на моём компьютере (вне репозитория). В Git только пустой ключ `ConnectionStrings:Default`.
- **Какой SQL соответствует `.Where`?** `WHERE` с тем же условием (пример выше).
