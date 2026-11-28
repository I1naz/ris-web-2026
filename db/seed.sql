-- ============================================================================
-- Лабораторная работа 9: Тестовые данные (Seed Data)
-- Заполнение справочников и главного объекта со всеми четырьмя статусами
-- ============================================================================

-- Очистка таблиц перед вставкой
TRUNCATE TABLE tickets, services, users RESTART IDENTITY CASCADE;

-- 1. Пользователи системы (минимум 2: регистратор и оператор)
INSERT INTO users (login, full_name, role, window_number, is_active) VALUES
('kiosk_admin', 'Смирнова Анна Викторовна', 'Registrar', NULL, TRUE),
('operator_01', 'Каримов Рустем Рашидович', 'Operator', 3, TRUE),
('operator_02', 'Фахрутдинова Лилия Ильдаровна', 'Operator', 5, TRUE),
('dept_manager', 'Зайнуллин Ильназ Ильясович', 'Manager', NULL, TRUE);

-- 2. Справочник государственных услуг (минимум 2 услуги)
INSERT INTO services (code, name, category, standard_duration_minutes, is_active) VALUES
('SRV-PASSPORT', 'Выдача и замена паспорта гражданина РФ', 'Миграционный учет', 20, TRUE),
('SRV-EGRN', 'Государственный кадастровый учет и регистрация прав ЕГРН', 'Росреестр', 30, TRUE),
('SRV-INN', 'Постановка на учет физического лица в налоговом органе (ИНН)', 'ФНС России', 15, TRUE),
('SRV-DRIVER', 'Замена национального водительского удостоверения', 'МВД России', 20, TRUE);

-- 3. Главный объект: талоны электронной очереди (представлены ВСЕ 4 статуса)
INSERT INTO tickets (number, title, site_id, description, status, created_by_user_id, assignee_user_id, created_at, updated_at) VALUES
-- Статус New (без назначенного оператора)
('A-101', 'Галимов Р. М. / Замена паспорта РФ', 1, 'Достижение возраста 45 лет, комплект документов проверен.', 'New', 1, NULL, CURRENT_TIMESTAMP - INTERVAL '35 minutes', NULL),
('A-102', 'Сабиров Т. М. / Первичное получение паспорта', 1, 'Получение паспорта по достижении 14 лет.', 'New', 1, NULL, CURRENT_TIMESTAMP - INTERVAL '15 minutes', NULL),

-- Статус InProgress (обязательно назначен оператор)
('B-204', 'Николаева Е. С. / Регистрация прав ЕГРН', 2, 'Договор купли-продажи квартиры, пакет на 3 объекта.', 'InProgress', 1, 2, CURRENT_TIMESTAMP - INTERVAL '25 minutes', CURRENT_TIMESTAMP - INTERVAL '10 minutes'),

-- Статус Closed (обслужен и закрыт)
('C-012', 'Васильев А. В. / Оформление ИНН', 3, 'Свидетельство ИНН выдано заявителю под роспись.', 'Closed', 1, 3, CURRENT_TIMESTAMP - INTERVAL '50 minutes', CURRENT_TIMESTAMP - INTERVAL '20 minutes'),

-- Статус Cancelled (неявка заявителя к окну)
('D-005', 'Михайлов К. С. / Замена водительского удостоверения', 4, 'Неявка заявителя к окну приема в течение 10 минут после вызова.', 'Cancelled', 1, 2, CURRENT_TIMESTAMP - INTERVAL '40 minutes', CURRENT_TIMESTAMP - INTERVAL '30 minutes');
