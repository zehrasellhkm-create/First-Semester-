# Система управления заявками на допуск в лабораторию

РИС и Web — лабораторные и курсовая работа · КГЭУ · 2026/2027

- **Студент:** Хаким Зохра Салсабиль
- **Группа:** ТРИС-2-23
- **Заказчик:** учебные лаборатории кафедры КГЭУ
- **Главный объект:** заявка на допуск (`/api/access-requests`), справочник — лаборатория (`laboratoryId`)
- **Сценарий:** студент создаёт заявку → заведующий лабораторией назначает инженера → инженер переводит заявку в работу

## Стек и версии

| Узел | Технология | Порт |
|---|---|---|
| Клиент | Vue 3 + Vite, JavaScript, vue-router (Node.js 22 LTS или новее) | http://localhost:5173 |
| Сервер | ASP.NET Core Web API, .NET 8 (SDK 8 или новее), EF Core 8 + Npgsql | http://localhost:5000 |
| База | PostgreSQL 16 (подойдёт 14+) | localhost:5432 |

Браузер не подключается к PostgreSQL напрямую: только Vue → API → база.

## Развёртывание с нуля

### 1. База данных

Установить PostgreSQL и создать учебную базу `lab_access`:

```
createdb lab_access
```

Пароль PostgreSQL — тот, что задали при установке PostgreSQL, в файлы репозитория его не кладём.

### 2. Строка подключения (локальный секрет, не в Git)

```
cd backend
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=lab_access;Username=postgres;Password=ВАШ_ПАРОЛЬ"
```

`user-secrets` хранится вне репозитория (в профиле пользователя). В `appsettings.json` ключ `ConnectionStrings:Default` пустой.

Пример формата строки подключения без пароля — `backend/appsettings.Development.json.example`. Настоящий пароль в файлы репозитория не пишем: значение задаётся только через user-secrets.

### 3. Миграции (таблицы, справочник лабораторий, учебные пользователи)

Один раз установить инструмент: `dotnet tool install --global dotnet-ef --version 8.*`

```
cd backend
dotnet ef database update
```

Миграции лежат в `backend/Migrations`. Таблицы `laboratories`, `users`, `access_requests` совпадают с `db/schema.sql`.

### 4. Запуск сервера

```
cd backend
dotnet run
```

Swagger: http://localhost:5000/swagger · проверка доступности: http://localhost:5000/health

### 5. Запуск клиента (второй терминал)

```
cd frontend
cp .env.example .env
npm install
npm run dev
```

Открыть http://localhost:5173. В `.env`: `VITE_API_BASE_URL=http://localhost:5000`, `VITE_USE_MOCK=false` (mock из ЛР6 выключен).

## Учебные логины

Пароль у всех: `Passw0rd!` (учебный контур; в базе хранится только hash).

| Логин | Роль | Что может |
|---|---|---|
| `student` | Студент | создаёт заявку, видит свои |
| `head` | Заведующий лабораторией | видит все, назначает инженера |
| `engineer` | Инженер лаборатории | меняет статус назначенных ему заявок |
| `engineer2` | Инженер лаборатории | второй инженер: для проверки 403 на чужой заявке |

Вход — HTTP cookie (ASP.NET Core Cookie Authentication + PasswordHasher из ASP.NET Identity). JWT не используется. Права — `docs/role-matrix.md`.

## Проверка одного сценария (один id везде)

1. Войти `student` → «Создать» → заполнить форму → «Создать». В F12 → Network: `POST /api/access-requests` → **201**, в ответе `id`.
2. В базе: `SELECT id, number, title, status, assignee_user_id FROM access_requests WHERE id = <id>;`
3. «Выйти» → войти `head` → в строке заявки выбрать «Инженер Сидоров С. С.» → «Назначить» (`PATCH …/assignee` → 200).
4. «Выйти» → войти `engineer` → «В работу» (`PATCH …/status` → 200, статус `InProgress`).
5. Остановить сервер (Ctrl+C), снова `dotnet run`, обновить список — заявка на месте.

Отказы: без входа `POST` → **401**; `engineer2` меняет статус чужой заявки → **403**. Подробно: `docs/acceptance-check.md`.

## Что где лежит

| Папка / файл | Что внутри |
|---|---|
| `docs/` | ЛР1–ЛР2: требования, архитектура, модель данных, API; `role-matrix.md`, `acceptance-check.md`, `known-defects.md`, `predefense-check.md`, `kursovaya-zapiska.md` |
| `docs/reports/` | отчёты lab-05 … lab-13 |
| `docs/api-collection/` | коллекция Postman (ЛР8–ЛР11) |
| `frontend/` | клиент Vue (ЛР3–ЛР6, ЛР11–ЛР12) |
| `backend/` | ASP.NET Core API (ЛР7–ЛР11), миграции EF Core |
| `db/` | ЛР9: `schema.sql`, `seed.sql`, `queries.sql` |

## API

| Метод и путь | Кто | Успех | Отказы |
|---|---|---|---|
| `POST /api/auth/login` | все | 200 + cookie | 400, 401 |
| `POST /api/auth/logout` | все | 204 | — |
| `GET /api/auth/me` | вошедший | 200 | 401 |
| `GET /api/access-requests` | вошедший (студент — свои, инженер — назначенные, заведующий — все) | 200, массив или `[]` | 401 |
| `GET /api/access-requests/{id}` | вошедший | 200 | 401, 403, 404 |
| `POST /api/access-requests` | студент | 201: `id`, `number`, `status: New` | 400, 401, 403 |
| `PATCH /api/access-requests/{id}/assignee` | заведующий | 200 | 400, 401, 403, 404, 409 |
| `PATCH /api/access-requests/{id}/status` | назначенный инженер | 200 | 400, 401, 403, 404, 409 |
| `GET /api/laboratories` | вошедший | 200 | 401 |
| `GET /api/engineers` | заведующий | 200 | 401, 403 |

DELETE нет. Назначение и смена статуса — два разных PATCH. Ошибки — ProblemDetails; при неожиданном сбое клиент получает 500 без stack trace, на сервере — одна строка лога.

- Поля создания: `title` 5–80, `description` 10–500, `laboratoryId` — существующая лаборатория.
- Переходы статуса: `New → InProgress → Closed`, а также `New/InProgress → Cancelled`. Без исполнителя — 409.
- Коллекция: `docs/api-collection/access-requests.postman_collection.json` → Postman → Import → Run collection. Базовый URL — переменная `baseUrl` = `http://localhost:5000`. Те же запросы — в `backend/LabAccess.Api.http`.
- Учебный сбой для проверки лога: в `backend/appsettings.Development.json` поставить `"SimulateCreateFailure": true`, перезапустить сервер, создать заявку. В консоли появится `CreateAccessRequest failed; laboratoryId=2; error=InvalidOperationException`. После проверки вернуть `false`.

## SQL (ЛР9)

Отдельная учебная база для ручных скриптов, чтобы не мешать миграциям:

```
createdb lab_access_sql
psql -d lab_access_sql -f db/schema.sql
psql -d lab_access_sql -f db/seed.sql
psql -d lab_access_sql -f db/queries.sql
```

`schema.sql` можно запускать повторно: в начале он удаляет только свои учебные таблицы. `queries.sql` работает и на базе приложения `lab_access` (имена таблиц те же).

## Хранение данных

- **ЛР7–ЛР8:** данные заявок были в памяти, после перезапуска пропадали. `/health` — только доступность процесса (liveness), не доказывает, что заявки создаются.
- **С ЛР10:** данные в PostgreSQL через EF Core, после перезапуска API заявки остаются.

## Известные ограничения

См. `docs/known-defects.md`. Регистрации и «забыли пароль» нет (вне рамок семестра). Запас под ВКР — `docs/project-proposal.md`, раздел 7.

Поставка — этот локальный контур (лекция 17), не облако.
