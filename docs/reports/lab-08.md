# ЛР8. REST: заявки на допуск и проверка полей

Базовый адрес: http://localhost:5000. Ресурс: `/api/access-requests` (имена из ЛР2). Данные пока в памяти, после перезапуска пропадают.

## Маршруты

| Метод и путь | Успех | Отказы |
|---|---|---|
| `POST /api/access-requests` | 201 | 400 |
| `GET /api/access-requests` | 200 (`[]` если пусто) | — |
| `GET /api/access-requests/{id}` | 200 | 404 |
| `PATCH /api/access-requests/{id}/assignee` | 200 | 400, 404, 409 |
| `PATCH /api/access-requests/{id}/status` | 200 | 400, 404, 409 |

## Устройство

- `Dtos/CreateAccessRequestRequest.cs` — вход создания: только `title`, `laboratoryId`, `description`. Проверки длины — атрибутами на DTO, `[ApiController]` сам отвечает 400.
- `Dtos/AccessRequestResponse.cs` — ответ для чтения. `Dtos/AssignRequest.cs`, `Dtos/ChangeStatusRequest.cs` — тела двух PATCH.
- `Models/AccessRequest.cs` — то, что храним (сущность), и четыре статуса `New`, `InProgress`, `Closed`, `Cancelled`.
- `Services/TicketService.cs` — список в памяти, счётчик id, правила процесса (409).
- `Controllers/TicketsController.cs` — принимает HTTP, вызывает сервис, переводит результат в код.
- Пользователь: заголовок `X-User-Id`.

## Коллекция

`docs/api-collection/access-requests.postman_collection.json` — 11 запросов с автоматическими проверками (Run collection):

| Запрос | Ожидание |
|---|---|
| Список | 200, массив |
| Создание | 201, `id`, `number`, `status: New` |
| Короткий title `abc` | 400 |
| Клиент прислал `status: Closed` | 201, но `status: New` |
| Одна заявка | 200 |
| id 999999 | 404 |
| PATCH status без исполнителя | 409 |
| PATCH assignee | 200, статус не изменился |
| PATCH status чужим инженером | 409 |
| PATCH status назначенным инженером → InProgress | 200 |
| PATCH status → Closed | 200 |

Скрин: результат Run collection в Postman.

## Лог неожиданной ошибки

Учебный сбой: `"SimulateCreateFailure": true` в `appsettings.Development.json`, успешный POST.

Строка в консоли `dotnet run`:

```
fail: LabAccess.Api.Controllers.TicketsController[0]
      CreateAccessRequest failed; laboratoryId=2; error=InvalidOperationException
```

Клиент получает:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.6.1",
  "title": "Не удалось обработать запрос",
  "status": 500
}
```

Без stack trace, путей к файлам, тела запроса и секретов. После проверки флаг возвращён в `false`.

Скрин: строка лога в консоли.

## Чеклист

| Пункт | да/нет |
|---|---|
| POST создаёт запись и возвращает 201 | да |
| Ответ содержит id, number, status: "New" | да |
| Короткий title возвращает 400 | да |
| Несуществующий id возвращает 404 | да |
| Нарушение правила процесса возвращает 409 | да |
| Есть два разных PATCH | да |
| DELETE отсутствует | да |
| Все четыре статуса написаны одинаково | да |
| Коллекция лежит в /docs/api-collection/ | да |
| В коллекции есть 201, 400, 404 и 409 | да |
| README указывает http://localhost:5000 | да |
| README говорит, что данные пока в памяти | да |
| В отчёте есть доказательство строки лога | да |
| Клиент не получает stack trace | да |
| Изменения добавлены в Git отдельным коммитом | да |

## Вопросы защиты

- **Почему назначение и статус — два PATCH?** Это два разных действия разных ролей: заведующий назначает, инженер меняет статус. У каждого свои проверки и свои ошибки.
- **Чем 400 отличается от 409?** 400 — плохо само тело запроса (короткая тема, не число). 409 — тело правильное, но действие нарушает правила процесса (статус без исполнителя, чужая заявка).
- **Почему пустой список — 200, а не 404?** Ресурс `/api/access-requests` существует, в нём просто нет записей. 404 — только когда нет записи с конкретным id.
- **Чем DTO не строка таблицы?** DTO — что можно прислать или получить по сети. Сущность — что хранится. Во входном DTO нет id и status, поэтому клиент не может создать заявку сразу закрытой.
- **Что видит клиент и разработчик при сбое?** Клиент — безопасный 500 «Не удалось обработать запрос». Разработчик — строку лога: операция, laboratoryId, тип ошибки.
