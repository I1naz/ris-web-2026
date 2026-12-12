-- ============================================================================
-- Лабораторная работа 9: PostgreSQL и SQL
-- Схема реляционной базы данных ИС управления электронной очередью МФЦ
-- Имена в snake_case, соответствие 3NF, явные PK, FK, CHECK и индексы.
-- ============================================================================

-- Безопасный учебный сброс схемы при повторном запуске (в порядке зависимостей FK)
DROP TABLE IF EXISTS tickets CASCADE;
DROP TABLE IF EXISTS services CASCADE;
DROP TABLE IF EXISTS users CASCADE;

-- ----------------------------------------------------------------------------
-- 1. Справочник пользователей системы (сотрудники МФЦ: регистраторы, операторы)
-- ----------------------------------------------------------------------------
CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    login VARCHAR(50) NOT NULL UNIQUE,
    full_name VARCHAR(150) NOT NULL,
    role VARCHAR(30) NOT NULL CHECK (role IN ('Registrar', 'Operator', 'Manager')),
    window_number INT CHECK (window_number > 0),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- ----------------------------------------------------------------------------
-- 2. Справочник государственных/муниципальных услуг МФЦ (site_id / service_id)
-- ----------------------------------------------------------------------------
CREATE TABLE services (
    id SERIAL PRIMARY KEY,
    code VARCHAR(20) NOT NULL UNIQUE,
    name VARCHAR(200) NOT NULL,
    category VARCHAR(100) NOT NULL,
    standard_duration_minutes INT NOT NULL DEFAULT 15 CHECK (standard_duration_minutes > 0),
    is_active BOOLEAN NOT NULL DEFAULT TRUE
);

-- ----------------------------------------------------------------------------
-- 3. Главная таблица: Талоны электронной очереди (Tickets)
-- ----------------------------------------------------------------------------
CREATE TABLE tickets (
    id SERIAL PRIMARY KEY,
    number VARCHAR(30) NOT NULL UNIQUE,
    title VARCHAR(100) NOT NULL,
    site_id INT NOT NULL REFERENCES services(id) ON DELETE RESTRICT,
    description VARCHAR(500) NOT NULL,
    status VARCHAR(20) NOT NULL CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    created_by_user_id INT NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    assignee_user_id INT REFERENCES users(id) ON DELETE SET NULL,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP WITH TIME ZONE
);

-- ----------------------------------------------------------------------------
-- 4. Обязательные индексы (ускорение фильтрации и соединений)
-- ----------------------------------------------------------------------------

-- Индекс для ускорения фильтрации и группировки талонов по статусу очереди:
-- ускоряет SELECT WHERE status = 'New' и GROUP BY status на мониторах операторов и табло зала
CREATE INDEX tickets_status_idx ON tickets (status);

-- Индекс по внешнему ключу услуги:
-- ускоряет соединение JOIN services ON services.id = tickets.site_id и выборки талонов по видам услуг
CREATE INDEX tickets_site_id_idx ON tickets (site_id);

-- Индекс по дате создания талона:
-- ускоряет сортировку ORDER BY created_at DESC при открытии списка талонов
CREATE INDEX tickets_created_at_idx ON tickets (created_at DESC);
