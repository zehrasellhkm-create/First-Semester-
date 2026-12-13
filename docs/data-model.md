# Модель данных. Тема: Допуск в лабораторию

Связано с: [lab-01-requirements.md](lab-01-requirements.md), [api-contract.md](api-contract.md)

## Словарь проекта

| Термин курса | Термин моей темы |
|---|---|
| Ticket | Заявка на допуск (`AccessRequest`) |
| Site | Лаборатория (`Laboratory`) |
| User | Студент / Инженер лаборатории / Заведующий лабораторией |

Дальше в документах используется только термин «заявка на допуск» (`AccessRequest`).

## Сущности

### AccessRequest (главный объект)

| Поле | Тип | Ключ | Пояснение |
|---|---|---|---|
| `id` | integer | PK | машинный идентификатор, ставит сервер |
| `number` | varchar(20) | — | человеческий номер, например «ДОП-104», ставит сервер |
| `title` | varchar(80), не короче 5 | — | заголовок |
| `description` | varchar(500), не короче 10 | — | описание |
| `status` | varchar(20) | — | New, InProgress, Closed, Cancelled |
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
| `role` | varchar(20) | — | Student, Engineer, Head |
| `passwordHash` | varchar(255) | — | hash пароля (ЛР11), не пароль |

`id` и `number` — разные поля: `id` используется в адресах (`/api/access-requests/17`), `number` показывается человеку.

## ER-диаграмма

```mermaid
erDiagram
    Laboratory ||--o{ AccessRequest : "одна лаборатория — много заявок"
    User ||--o{ AccessRequest : "один пользователь создаёт много заявок (createdByUserId)"
    User |o--o{ AccessRequest : "один пользователь назначен на много заявок (assigneeUserId, необязательно)"

    Laboratory {
        int id PK
        string name
    }
    User {
        int id PK
        string login
        string fullName
        string role
    }
    AccessRequest {
        int id PK
        string number
        string title
        string description
        string status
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

Название лаборатории хранится в сущности Laboratory один раз. AccessRequest содержит только внешний ключ `laboratoryId`. При переименовании лаборатории меняется одна строка, поэтому текст названия не дублируется в заявках.
