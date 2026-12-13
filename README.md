# РИС и Web — Лабораторные

- **Студент:** Хаким Зохра Салсабиль
- **Группа:** ТРИС-2-23
- **Тема:** Система управления заявками на допуск в лабораторию
- **Статус темы:** ждём утверждения
- **Стек:** Vue 3 (frontend) + ASP.NET Core (backend) + PostgreSQL (позже, ЛР10)

## Документация

### ЛР1
- [Заявка на тему](docs/project-proposal.md)
- [Требования](docs/lab-01-requirements.md)

### ЛР2
- [Архитектура](docs/architecture.md)
- [Модель данных](docs/data-model.md)
- [API](docs/api-contract.md)
- [Матрица требований](docs/requirements-matrix.md)

## Запуск клиента (ЛР3)

Нужен Node.js LTS.

```
cd frontend
npm install
npm run dev
```

Открыть адрес, который напишет терминал (обычно http://localhost:5173).

## ЛР4: компоненты и маршруты

Маршруты клиента (Vue Router):

| Адрес | Экран |
|---|---|
| / | список заявок |
| /new | создание заявки |
| /login | вход |

Структура frontend/src:

- App.vue: AppHeader и router-view
- router.js: три маршрута
- ticketsStore.js: единственный общий массив заявок
- components/AppHeader.vue, components/TicketTable.vue
- pages/TicketList.vue, pages/TicketNew.vue, pages/Login.vue

Таблица получает массив через props, источник данных: ticketsStore.js.

## ЛР5: форма и список в памяти

Форма создания (/new) добавляет заявку в общий массив в ticketsStore.js. Сервера и базы данных пока нет, список хранится только в памяти браузера.

Проверки на клиенте:

- title: 5–80 символов после trim
- laboratoryId: целое число больше нуля (v-model.number)
- description: 10–500 символов

Что происходит при отправке:

- корректные данные: запись со статусом New добавляется в список, открывается страница /
- некорректные данные: запись не добавляется, под полем показывается ошибка
- Enter не перезагружает страницу (@submit.prevent)
- после F5 добавленные записи исчезают: это ожидаемо, сервера и БД пока нет

Отчёт: docs/reports/lab-05.md
## ЛР6: клиент API и mock

API-модуль: frontend/src/api/tickets.js (getTickets, createTicket). Режим mock или fetch переключается константой USE_MOCK. Адрес API берётся из VITE_API_BASE_URL (см. frontend/.env.example).

Состояния списка: загрузка, пусто, данные, ошибка. Отказы: 400 (Проверьте поля), 500 (Сервер не смог обработать запрос), нет связи.

Отчёт: docs/reports/lab-06.md

## ЛР7: каркас Web API (backend)

Проект ASP.NET Core Web API (.NET 8) в папке `backend`, рядом с `frontend` и `docs`.

Нужен .NET SDK 8 или новее (проверка: `dotnet --version`).

```
cd backend
dotnet run
```

- Порт: **5000** (как в схеме ЛР2, задан в `backend/Properties/launchSettings.json`)
- Swagger: http://localhost:5000/swagger (только в режиме Development)
- Проверка доступности: http://localhost:5000/health → `ok`
- Информация: http://localhost:5000/info → имя приложения и среда
- Тестовый GET: http://localhost:5000/api/access-requests → `[]`

Структура backend: `Controllers` (TicketsController), `Services` (TicketService), `Models` (AccessRequest), `Data` (InMemoryStore). TicketService и хранилище зарегистрированы в DI (`Program.cs`).

> **Данные заявок пока в памяти, после перезапуска пропадут.** После Ctrl+C и нового `dotnet run` список пустой.
>
> **/health — только доступность процесса (liveness).** Успешный /health не означает, что заявки создаются: создание заявки (POST) появится в ЛР8.

Клиент Vue к серверу пока не подключён, CORS не настроен (стыковка в ЛР12). Папки `bin` и `obj` не входят в Git.

Отчёт: docs/reports/lab-07.md

## ЛР8: REST заявок на допуск

Запуск как в ЛР7: `cd backend`, `dotnet run`. Базовый адрес: **http://localhost:5000**, Swagger: http://localhost:5000/swagger.

Имена из ЛР2 (docs/api-contract.md): ресурс `/api/access-requests`, справочник `laboratoryId`.

| Метод и путь | Успех | Отказы |
|---|---|---|
| `POST /api/access-requests` | 201: `id`, `number`, `status: New` | 400 |
| `GET /api/access-requests` | 200, массив или `[]` | — |
| `GET /api/access-requests/{id}` | 200 | 404 |
| `PATCH /api/access-requests/{id}/assignee` | 200 | 400, 404, 409 |
| `PATCH /api/access-requests/{id}/status` | 200 | 400, 404, 409 |

DELETE нет. Назначение и смена статуса — два разных PATCH.

- Поля создания: `title` 5–80, `description` 10–500, `laboratoryId` целое > 0. `id`, `number`, `status: New` и пустого исполнителя задаёт сервер.
- **Кто вызывает:** заголовок `X-User-Id` (настоящий вход в ЛР11). Статус меняет только назначенный исполнитель: `X-User-Id` = `assigneeUserId`.
- Правила процесса (409): нельзя менять статус без исполнителя; чужой инженер не меняет статус; переходы только New → InProgress → Closed, а также New/InProgress → Cancelled; нельзя назначить исполнителя закрытой или отменённой заявке.
- Ошибки одним видом JSON (ProblemDetails). При неожиданном сбое клиент получает 500 без stack trace, на сервере пишется одна строка лога: `CreateAccessRequest failed; laboratoryId=2; error=InvalidOperationException`.
- Учебный сбой для проверки лога: в `backend/appsettings.Development.json` поставить `"SimulateCreateFailure": true`, перезапустить сервер, сделать успешный POST. После проверки вернуть `false`.

> **Данные заявок пока в памяти, после перезапуска пропадут.**

**Коллекция запросов:** `docs/api-collection/access-requests.postman_collection.json`. Postman → Import → выбрать файл → Run collection. Базовый URL — переменная `baseUrl` = `http://localhost:5000`. Запускать по порядку на только что запущенном сервере. Те же запросы есть в `backend/LabAccess.Api.http`.

Отчёт: docs/reports/lab-08.md


## ЛР9: PostgreSQL и SQL

Папка `db`: `schema.sql` (таблицы `laboratories`, `users`, `access_requests`, PK, FK, CHECK четырёх статусов, индексы), `seed.sql` (3 лаборатории, 4 пользователя, заявки во всех четырёх статусах), `queries.sql` (фильтр, сортировка, JOIN, GROUP BY, проверка CHECK).

```
createdb lab_access_sql
psql -d lab_access_sql -f db/schema.sql
psql -d lab_access_sql -f db/seed.sql
psql -d lab_access_sql -f db/queries.sql
```

Повторный запуск: `schema.sql` в начале удаляет только свои учебные таблицы (`DROP TABLE IF EXISTS … CASCADE`).

Пароль PostgreSQL — тот, что задали при установке PostgreSQL, в файл не кладём.

Отчёт: docs/reports/lab-09.md

## ЛР10: API и PostgreSQL (EF Core)

Сервер больше не хранит заявки в памяти: `TicketService` работает с PostgreSQL через EF Core (`backend/Data/AppDbContext.cs`). Маршруты, JSON и коды — как в ЛР8. Кто вызывает — пока заголовок `X-User-Id`.

1. Создать базу приложения: `createdb lab_access`
2. Строка подключения — локальный секрет, не в Git:
   ```
   cd backend
   dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=lab_access;Username=postgres;Password=ВАШ_ПАРОЛЬ"
   ```
   Пароль — тот, что задали при установке PostgreSQL. В `appsettings.json` ключ пустой.
3. Миграции (папка `backend/Migrations` в Git): `dotnet tool install --global dotnet-ef --version 8.*`, затем `dotnet ef database update`
4. `dotnet run`

> **Данные заявок теперь в PostgreSQL:** после перезапуска API заявка на месте. (В ЛР7–ЛР8 данные были в памяти и пропадали.)

Отчёт: docs/reports/lab-10.md

## ЛР11: вход и доступ

Способ входа один: **HTTP cookie** (ASP.NET Core Cookie Authentication). Пароли в `users.password_hash` — hash `PasswordHasher` из ASP.NET Identity, не текст и не Base64.

Учебные логины (пароль у всех `Passw0rd!`, учебный контур):

| Логин | Роль |
|---|---|
| `student` | студент: создаёт заявку |
| `head` | заведующий лабораторией: назначает инженера |
| `engineer` | инженер: меняет статус своей заявки |
| `engineer2` | второй инженер: для проверки 403 |

- `POST /api/auth/login`, `POST /api/auth/logout`, `GET /api/auth/me`. В Swagger: сначала `login`, дальше cookie отправляется сама.
- Без входа любой запрос к заявкам → **401**. Чужая роль или чужая заявка → **403**. Заголовок `X-User-Id` больше не нужен.
- Матрица «роль × действие»: `docs/role-matrix.md`.
- Экран `/login` во Vue отправляет вход на сервер (CORS разрешён только для http://localhost:5173).

Отчёт: docs/reports/lab-11.md
