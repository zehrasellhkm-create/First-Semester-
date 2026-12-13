# Матрица ролей (ЛР11)

Тема: система управления заявками на допуск в лабораторию. Роли из ЛР1 (`docs/lab-01-requirements.md`).

## Учебные учётки

| Логин | Роль | Пароль (учебный) |
|---|---|---|
| `student` | Студент (создаёт заявку) | `Passw0rd!` |
| `head` | Заведующий лабораторией (назначает инженера) | `Passw0rd!` |
| `engineer` | Инженер лаборатории (меняет статус своих) | `Passw0rd!` |
| `engineer2` | Инженер лаборатории (второй, для проверки 403) | `Passw0rd!` |

Пароли в PostgreSQL хранятся как hash (`users.password_hash`, PasswordHasher из ASP.NET Identity), не этот текст. В Git — только учебные логины, не строка подключения к БД.

Способ входа один: **HTTP cookie** (cookie `lab_access_auth`, HttpOnly, SameSite=Lax).

## Матрица «роль × действие»

| Действие | Студент | Заведующий | Инженер | Гость (не вошёл) |
|---|---|---|---|---|
| `POST /api/access-requests` создать заявку | да → 201 | нет → 403 | нет → 403 | нет → 401 |
| `PATCH …/assignee` назначить инженера | нет → 403 | да → 200 | нет → 403 | нет → 401 |
| `PATCH …/status` своей назначенной заявки | нет → 403 | нет → 403 | да → 200 | нет → 401 |
| `PATCH …/status` чужой заявки | нет → 403 | нет → 403 | нет → 403 | нет → 401 |
| `GET /api/access-requests` список | свои | все | назначенные ему | нет → 401 |
| `GET /api/access-requests/{id}` | своя → 200, чужая → 403 | любая → 200 | назначенная → 200, иначе 403 | нет → 401 |

Заведующий не меняет статус: по ЛР1 статус двигает только назначенный инженер.

## Где проверяется в коде

| Проверка | Файл |
|---|---|
| Не вошёл → 401 | `[Authorize]` на `backend/Controllers/TicketsController.cs`; `OnRedirectToLogin` в `backend/Program.cs` |
| Роль не та → 403 | `[Authorize(Roles = ...)]` на методах `TicketsController` |
| Чужая заявка → 403 | `TicketService.ChangeStatusAsync`: `item.AssigneeUserId != user.Id` (`backend/Services/TicketService.cs`) |
| Пароль → hash | `backend/Services/AuthService.cs` (`PasswordHasher.VerifyHashedPassword`) |

## Доказательства на сдаче

| Проверка | Ожидание | Где смотреть |
|---|---|---|
| POST без входа | 401 | Swagger / Network |
| `engineer2` → статус заявки, назначенной `engineer` | 403 | Swagger / Postman (запрос 14) |
| Описание `<script>alert(1)</script>` | текст на экране, alert не всплывает | Vue UI |
| Столбец `users.password_hash` | `AQAAAAIAAYag…`, не `Passw0rd!` | psql / pgAdmin |
