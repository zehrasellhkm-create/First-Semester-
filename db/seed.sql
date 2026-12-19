-- ЛР9. Учебные данные: 3 лаборатории, 3 роли, 4 статуса, 4 пользователя, заявки во всех четырёх статусах.
-- Запускать после schema.sql.
-- password_hash — hash учебного пароля Passw0rd!, посчитанный PasswordHasher из ASP.NET Identity.

INSERT INTO laboratories (id, name) VALUES
    (1, 'Лаборатория электротехники'),
    (2, 'Лаборатория микроконтроллеров'),
    (3, 'Лаборатория релейной защиты');

-- Справочник ролей (code — как в API)
INSERT INTO roles (id, code, name) VALUES
    (1, 'Student',  'Студент'),
    (2, 'Head',     'Заведующий'),
    (3, 'Engineer', 'Инженер');

-- Справочник статусов (code — как в API)
INSERT INTO statuses (id, code, name) VALUES
    (1, 'New',        'Новая'),
    (2, 'InProgress', 'В работе'),
    (3, 'Closed',     'Закрыта'),
    (4, 'Cancelled',  'Отменена');

INSERT INTO users (id, login, full_name, role_id, password_hash) VALUES
    (1, 'student',   'Студент Иванов И. И.',        1, 'AQAAAAIAAYagAAAAEIviXvj+GqC7s/qqrmJ1SaIZo/IXELbOGpynV/zMXwID8mKn8EzVMn7tEjDMGazMMQ=='),
    (2, 'head',      'Заведующий Петров П. П.',     2, 'AQAAAAIAAYagAAAAEAYfCg81ASCiboNyW52a8MQvi2KP4Ge5vwXO3DXEhB/dC94NOZd2/BcXF1TOmEIxvA=='),
    (3, 'engineer',  'Инженер Сидоров С. С.',       3, 'AQAAAAIAAYagAAAAECu//Fd2lKfJo2ixuYziUW7nsaateDvUYEW+9/T12uvoLiTJ1+9GqycQOSkNRI41+g=='),
    (4, 'engineer2', 'Инженер Кузнецов К. К.',      3, 'AQAAAAIAAYagAAAAEJx3bB5Dq+1zEw4XHgI2XmcugXAbvExVEolGQSvpGve6T1nnUSd0VsV4MWPak/mpTQ==');

INSERT INTO access_requests
    (id, number, title, description, laboratory_id, status_id, created_at, created_by_user_id, assignee_user_id)
VALUES
    (1, 'ДОП-101', 'Допуск к стенду по микроконтроллерам', 'Нужен допуск на 3 занятия для выполнения ЛР',
        2, 1, '2026-11-20 10:00+03', 1, NULL),
    (2, 'ДОП-102', 'Допуск для курсового проекта',         'Нужен доступ к стенду релейной защиты на неделю',
        3, 1, '2026-11-21 11:30+03', 1, 3),
    (3, 'ДОП-103', 'Допуск к осциллографу',                'Измерения для лабораторной работы по электротехнике',
        1, 2, '2026-11-22 09:15+03', 1, 3),
    (4, 'ДОП-104', 'Повторный допуск после перерыва',      'Допуск истёк, нужно продлить на текущий семестр',
        1, 3, '2026-11-18 14:00+03', 1, 4),
    (5, 'ДОП-105', 'Допуск на выходной день',              'Хотел поработать в субботу, планы изменились',
        2, 4, '2026-11-19 16:45+03', 1, 4),
    (6, 'ДОП-106', 'Допуск к программатору',               'Прошивка микроконтроллера для дипломного проекта',
        2, 2, '2026-11-23 12:00+03', 1, 4);

-- Явные id выше не двигают счётчики IDENTITY: выставляем их, чтобы следующие INSERT не столкнулись
SELECT setval(pg_get_serial_sequence('laboratories', 'id'),    (SELECT max(id) FROM laboratories));
SELECT setval(pg_get_serial_sequence('roles', 'id'),           (SELECT max(id) FROM roles));
SELECT setval(pg_get_serial_sequence('statuses', 'id'),        (SELECT max(id) FROM statuses));
SELECT setval(pg_get_serial_sequence('users', 'id'),           (SELECT max(id) FROM users));
SELECT setval(pg_get_serial_sequence('access_requests', 'id'), (SELECT max(id) FROM access_requests));
