# ЛР7. Каркас Web API

Проект: `backend` (ASP.NET Core Web API, .NET 8, контроллеры). Создан командой `dotnet new webapi -o backend --use-controllers` в корне репозитория.

Запуск: `cd backend`, `dotnet run`. Адрес: http://localhost:5000, Swagger: http://localhost:5000/swagger.

## Что сделано

- Swagger открывается в режиме Development
- `GET /health` → `ok` (Minimal API)
- `GET /info` → имя приложения и среда (`Development`)
- Папки Controllers, Services, Models, Data
- `TicketsController` с одним тестовым `GET /api/access-requests` → `[]`
- Порт 5000 в `launchSettings.json`, как в схеме ЛР2
- `bin/` и `obj/` в `.gitignore`

## DI

Регистрирую TicketService, чтобы контроллер не делал new. Хранилище `InMemoryStore` и `TicketService` зарегистрированы как singleton: все запросы видят один общий список в памяти. На ЛР10 список заменится на PostgreSQL, контроллер переписывать не нужно.

## Чеклист: /health ≠ создание заявки

| Утверждение | да/нет |
|---|---|
| GET /health возвращает что-то вроде ok / Healthy без тела заявки | да |
| /health не принимает title / laboratoryId / description | да |
| Успешный /health не доказывает, что POST /api/… уже реализован | да |
| Создание заявки появится в ЛР8, не сегодня | да |
| В README явно: «данные заявок пока в памяти…» и «/health только доступность процесса (liveness)» | да |
| Другой студент по README открыл Swagger и отдельно вызвал /health | |

Вопрос: «Проверка /health успешна — заявка уже создаётся?» Ответ: нет, /health показывает только, что процесс запущен и отвечает. Контроллера и сервиса создания заявки пока нет, они будут в ЛР8.

## Скриншоты

- Swagger со списком адресов
- Ответ /health
- Ответ /info
