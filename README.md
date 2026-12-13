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

