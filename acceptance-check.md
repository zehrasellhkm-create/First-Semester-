# Проверка трёх критериев ЛР1 на стенде (ЛР12–ЛР13)

Стенд: Vue http://localhost:5173 → API http://localhost:5000 → PostgreSQL `lab_access`. Mock выключен (`VITE_USE_MOCK=false`).

Один id на все шаги: **id = 1 · number = ДОП-101** (14.12.2026)

| № | Критерий (ЛР1) | Шаг | Что ждали | Экран | Запрос (Network) | PostgreSQL | Факт |
|---|---|---|---|---|---|---|---|
| 1 | Создать заявку | Войти `student` → «Создать» → форма → «Создать» | 201, статус New, номер ДОП-… | новая строка в списке, статус «Новая (New)» | `POST /api/access-requests` → 201, в Response `id`, `number`, `status: New` | `SELECT id, number, status FROM access_requests WHERE id = 1;` → New | 201, строка 1 · ДОП-101 · New ✅ |
| 2 | Назначить исполнителя | Войти `head` → в строке выбрать инженера → «Назначить» | исполнитель сохранён, статус не изменился | столбец «Исполнитель» = Инженер Сидоров С. С. | `PATCH /api/access-requests/{id}/assignee` → 200 | `assignee_user_id = 3`, `status = New` | 200, исполнитель Сидоров, статус New ✅ |
| 3 | В работу | Войти `engineer` → «В работу» | статус InProgress | «В работе (InProgress)» | `PATCH /api/access-requests/{id}/status` → 200 | `status = InProgress` | 200, «В работе (InProgress)» ✅ |

SQL для всех трёх шагов:

```sql
SELECT id, number, title, status, assignee_user_id
FROM access_requests
WHERE id = 1;
```

## Отказы и сохранность

| Проверка | Как | Ожидание | Факт |
|---|---|---|---|
| Без входа | «Выйти» → Swagger `GET /api/access-requests` | 401 | 401 ✅ |
| Чужая заявка | войти `engineer2` → Swagger `GET /api/access-requests/1` | 403 | 403 «Это не ваша заявка» ✅ |
| Статус без исполнителя | новая заявка, `engineer` → `PATCH …/status` | 409 | |
| Рестарт API | Ctrl+C → `dotnet run` → обновить список | та же запись, тот же статус | id = 1, InProgress ✅ |
| XSS | описание `<script>alert(1)</script>` | текст на экране, диалога нет | |
