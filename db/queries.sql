-- ЛР9. Обязательные запросы. Запускать после schema.sql и seed.sql.

-- 1. Фильтр и сортировка: новые заявки, свежие сверху
SELECT number, title, status, created_at
FROM access_requests
WHERE status = 'New'
ORDER BY created_at DESC;

-- 2. JOIN: заявка с названием лаборатории (не только laboratory_id) и именем исполнителя
SELECT r.number,
       r.title,
       l.name       AS laboratory_name,
       r.status,
       u.full_name  AS assignee_name
FROM access_requests AS r
JOIN laboratories AS l ON l.id = r.laboratory_id
LEFT JOIN users   AS u ON u.id = r.assignee_user_id   -- LEFT: у новой заявки исполнителя может не быть
ORDER BY r.created_at DESC;

-- 3. GROUP BY: сколько заявок в каждом статусе (сводка для заведующего лабораторией)
SELECT status, COUNT(*) AS count
FROM access_requests
GROUP BY status
ORDER BY status;

-- 4. GROUP BY + JOIN: загрузка лабораторий — сколько заявок в каждой
SELECT l.name AS laboratory_name, COUNT(r.id) AS requests_count
FROM laboratories AS l
LEFT JOIN access_requests AS r ON r.laboratory_id = l.id
GROUP BY l.name
ORDER BY requests_count DESC, l.name;

-- 5. Проверка CHECK: статус Done база должна отклонить.
--    Внутри транзакции с ROLLBACK, чтобы ничего не осталось в данных.
BEGIN;
INSERT INTO access_requests (number, title, description, laboratory_id, status, created_by_user_id)
VALUES ('ДОП-999', 'Проверка ограничения', 'Статус Done должен быть отклонён', 1, 'Done', 1);
ROLLBACK;
