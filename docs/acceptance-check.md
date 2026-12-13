# Проверка трёх критериев ЛР1 на стенде (ЛР12–ЛР13)

Стенд: Vue http://localhost:5173 → API http://localhost:5000 → PostgreSQL `lab_access`. Mock выключен (`VITE_USE_MOCK=false`).

Один id на все шаги: **id = ____ · number = ДОП-____**

| № | Критерий (ЛР1) | Шаг | Что ждали | Экран | Запрос (Network) | PostgreSQL | Факт |
|---|---|---|---|---|---|---|---|
| 1 | Создать заявку | Войти `student` → «Создать» → форма → «Создать» | 201, статус New, номер ДОП-… | новая строка в списке, статус «Новая (New)» | `POST /api/access-requests` → 201, в Response `id`, `number`, `status: New` | `SELECT id, number, status FROM access_requests WHERE id = …;` → New | |
| 2 | Назначить исполнителя | Войти `head` → в строке выбрать инженера → «Назначить» | исполнитель сохранён, статус не изменился | столбец «Исполнитель» = Инженер Сидоров С. С. | `PATCH /api/access-requests/{id}/assignee` → 200 | `assignee_user_id = 3`, `status = New` | |
| 3 | В работу | Войти `engineer` → «В работу» | статус InProgress | «В работе (InProgress)» | `PATCH /api/access-requests/{id}/status` → 200 | `status = InProgress` | |

SQL для всех трёх шагов:

```sql
SELECT id, number, title, status, assignee_user_id
FROM access_requests
WHERE id = ____;
```

## Отказы и сохранность

| Проверка | Как | Ожидание | Факт |
|---|---|---|---|
| Без входа | «Выйти» → Swagger `POST /api/access-requests` | 401 | |
| Чужая заявка | войти `engineer2` → Swagger `PATCH /api/access-requests/{id}/status` | 403 | |
| Статус без исполнителя | новая заявка, `engineer` → `PATCH …/status` | 409 | |
| Рестарт API | Ctrl+C → `dotnet run` → обновить список | та же запись, тот же статус | |
| XSS | описание `<script>alert(1)</script>` | текст на экране, диалога нет | |
