# Модель данных. Тема: Допуск в лабораторию

Связано с: [lab-01-requirements.md](lab-01-requirements.md), [api-contract.md](api-contract.md)

## Словарь проекта

| Термин курса | Термин моей темы |
|---|---|
| Ticket | Заявка на допуск (`AccessRequest`) |
| Site | Лаборатория (`Laboratory`) |
| User | Студент / Инженер лаборатории / Заведующий лабораторией |
| Role, Status | Справочники ролей и статусов (`roles`, `statuses`) |

Дальше в документах используется только термин «заявка на допуск» (`AccessRequest`).

## Сущности

### AccessRequest (главный объект)

| Поле | Тип | Ключ | Пояснение |
|---|---|---|---|
| `id` | integer | PK | машинный идентификатор, ставит сервер |
| `number` | varchar(20) | — | человеческий номер, например «ДОП-104», ставит сервер |
| `title` | varchar(80), не короче 5 | — | заголовок |
| `description` | varchar(500), не короче 10 | — | описание |
| `statusId` | integer | FK → Status.id | статус; в API — код New, InProgress, Closed, Cancelled |
| `laboratoryId` | integer | FK → Laboratory.id | лаборатория |
| `createdByUserId` | integer | FK → User.id | кто создал (студент) |
| `assigneeUserId` | integer, NULL | FK → User.id | исполнитель; при создании пустой |

### Laboratory (справочник)

| Поле | Тип | Ключ |
|---|---|---|
| `id` | integer | PK |
| `name` | varchar(100) | — |

### User (пользователь)

| Поле | Тип | Ключ | Пояснение |
|---|---|---|---|
| `id` | integer | PK | |
| `login` | varchar(50) | — | уникальный |
| `fullName` | varchar(150) | — | |
| `roleId` | integer | FK → Role.id | роль; в API и cookie — код Student, Head, Engineer |
| `passwordHash` | varchar(255) | — | hash пароля (ЛР11), не пароль |

### Role (справочник ролей, Issue 9.3)

| Поле | Тип | Ключ | Значения |
|---|---|---|---|
| `id` | integer | PK | 1, 2, 3 |
| `code` | varchar(20), уникальный | — | Student, Head, Engineer |
| `name` | varchar(50) | — | Студент, Заведующий, Инженер |

### Status (справочник статусов, Issue 9.3)

| Поле | Тип | Ключ | Значения |
|---|---|---|---|
| `id` | integer | PK | 1, 2, 3, 4 |
| `code` | varchar(20), уникальный | — | New, InProgress, Closed, Cancelled |
| `name` | varchar(50) | — | Новая, В работе, Закрыта, Отменена |

`id` и `number` — разные поля: `id` используется в адресах (`/api/access-requests/17`), `number` показывается человеку.

## ER-диаграмма

```mermaid
erDiagram
    Laboratory ||--o{ AccessRequest : "одна лаборатория — много заявок"
    User ||--o{ AccessRequest : "один пользователь создаёт много заявок (createdByUserId)"
    User |o--o{ AccessRequest : "один пользователь назначен на много заявок (assigneeUserId, необязательно)"
    Status ||--o{ AccessRequest : "один статус — много заявок"
    Role ||--o{ User : "одна роль — много пользователей"

    Laboratory {
        int id PK
        string name
    }
    User {
        int id PK
        string login
        string fullName
        int roleId FK
    }
    Role {
        int id PK
        string code
        string name
    }
    Status {
        int id PK
        string code
        string name
    }
    AccessRequest {
        int id PK
        string number
        string title
        string description
        int statusId FK
        int laboratoryId FK
        int createdByUserId FK
        int assigneeUserId FK "может быть пустым"
    }
```

Связи словами:

- одна лаборатория — много заявок;
- один студент создаёт много заявок;
- один инженер может быть назначен на много заявок;
- у новой заявки исполнителя может не быть (0 или 1 исполнитель).

## Проверка 3НФ

Название лаборатории хранится в сущности Laboratory один раз. AccessRequest содержит только внешний ключ `laboratoryId`. При переименовании лаборатории меняется одна строка, поэтому текст названия не дублируется в заявках. Так же вынесены роли и статусы: в `users` хранится `roleId`, в заявке — `statusId`, а коды и названия — один раз в справочниках `roles` и `statuses`.
