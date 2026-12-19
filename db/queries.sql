-- ЛР9. Обязательные запросы. Запускать после schema.sql и seed.sql.

-- 1. Фильтр и сортировка: новые заявки, свежие сверху
SELECT r.number, r.title, s.code AS status, r.created_at
FROM access_requests AS r
JOIN statuses AS s ON s.id = r.status_id
WHERE s.code = 'New'
ORDER BY r.created_at DESC;

-- 2. JOIN: заявка с названием лаборатории (не только laboratory_id) и именем исполнителя
SELECT r.number,
       r.title,
       l.name       AS laboratory_name,
       s.code       AS status,
       u.full_name  AS assignee_name
FROM access_requests AS r
JOIN laboratories AS l ON l.id = r.laboratory_id
JOIN statuses     AS s ON s.id = r.status_id
LEFT JOIN users   AS u ON u.id = r.assignee_user_id   -- LEFT: у новой заявки исполнителя может не быть
ORDER BY r.created_at DESC;

-- 3. GROUP BY: сколько заявок в каждом статусе (сводка для заведующего лабораторией)
SELECT s.code AS status, COUNT(r.id) AS count
FROM statuses AS s
LEFT JOIN access_requests AS r ON r.status_id = s.id
GROUP BY s.id, s.code
ORDER BY s.id;

-- 4. GROUP BY + JOIN: загрузка лабораторий — сколько заявок в каждой
SELECT l.name AS laboratory_name, COUNT(r.id) AS requests_count
FROM laboratories AS l
LEFT JOIN access_requests AS r ON r.laboratory_id = l.id
GROUP BY l.name
ORDER BY requests_count DESC, l.name;

-- 5. Проверка FK: несуществующий статус (id = 99) база должна отклонить.
--    Внутри транзакции с ROLLBACK, чтобы ничего не осталось в данных.
BEGIN;
INSERT INTO access_requests (number, title, description, laboratory_id, status_id, created_by_user_id)
VALUES ('ДОП-999', 'Проверка ограничения', 'Несуществующий статус должен быть отклонён', 1, 99, 1);
ROLLBACK;
