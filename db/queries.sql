-- ============================================================================
-- Лабораторная работа 9: Обязательные аналитические SQL-запросы
-- ============================================================================

-- ----------------------------------------------------------------------------
-- Запрос 1: Фильтрация по статусу очереди и сортировка по времени создания
-- Назначение: отображение новых необслуженных талонов на мониторе администратора зала
-- ----------------------------------------------------------------------------
SELECT 
    number, 
    title, 
    status, 
    created_at
FROM tickets
WHERE status = 'New'
ORDER BY created_at DESC;

-- ----------------------------------------------------------------------------
-- Запрос 2: Реляционное соединение (JOIN) со справочником услуг и пользователями
-- Назначение: детальный реестр талонов с человекочитаемым названием услуги и ФИО оператора
-- ----------------------------------------------------------------------------
SELECT 
    t.number AS ticket_number,
    t.title AS applicant_title,
    s.name AS service_name,
    t.status,
    creator.full_name AS registered_by,
    COALESCE(operator.full_name, 'Окно не назначено') AS assigned_operator,
    COALESCE(operator.window_number::TEXT, '-') AS window_num,
    t.created_at
FROM tickets AS t
JOIN services AS s ON s.id = t.site_id
JOIN users AS creator ON creator.id = t.created_by_user_id
LEFT JOIN users AS operator ON operator.id = t.assignee_user_id
ORDER BY t.created_at DESC;

-- ----------------------------------------------------------------------------
-- Запрос 3: Агрегация (GROUP BY) с подсчетом количества по каждому статусу
-- Назначение: оперативная сводка текущей нагрузки отделения МФЦ
-- ----------------------------------------------------------------------------
SELECT 
    status, 
    COUNT(*) AS count
FROM tickets
GROUP BY status
ORDER BY status;

-- ----------------------------------------------------------------------------
-- Запрос 4: Группировка талонов по категориям и видам государственных услуг
-- Назначение: аналитика востребованности услуг в МФЦ
-- ----------------------------------------------------------------------------
SELECT 
    s.category,
    s.name AS service_name,
    COUNT(t.id) AS total_tickets,
    COUNT(CASE WHEN t.status = 'Closed' THEN 1 END) AS completed_tickets
FROM services AS s
LEFT JOIN tickets AS t ON t.site_id = s.id
GROUP BY s.id, s.category, s.name
ORDER BY total_tickets DESC;

-- ----------------------------------------------------------------------------
-- Запрос 5: Проверка ограничения целостности CHECK (демонстрация отказа СУБД)
-- Выполнение данного запроса вызывает ошибку: check constraint "tickets_status_check" violated
-- ----------------------------------------------------------------------------
-- INSERT INTO tickets (number, title, site_id, description, status, created_by_user_id)
-- VALUES ('ERR-001', 'Тестовый талон', 1, 'Попытка задать невалидный статус', 'Done', 1);
