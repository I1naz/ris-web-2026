# Распределенные информационные системы и Web-технологии (РИС и Web)

Учебный репозиторий для выполнения лабораторных работ по курсу **«Распределенные информационные системы и Web-технологии»** (КГЭУ, 2026/2027 уч. год).

## Студент
- **ФИО:** Зайнуллин Ильназ Ильясович
- **Группа:** ТРИС-1-23 (4 курс)
- **Направление подготовки:** 09.03.01 Информатика и вычислительная техника
- **Профиль:** Технологии разработки информационных систем и Web-приложений

---

## Тема проекта (тема ВКР)
- **Тема:** Разработка информационной системы управления приемом граждан и электронной очередью МФЦ
- **Организация:** ГБУ «Многофункциональный центр предоставления государственных и муниципальных услуг в Республике Татарстан» (ГБУ МФЦ в РТ)
- **Статус темы:** утверждено
- **Технологический стек:** Vue 3 (клиент) + ASP.NET Core Web API (сервер) + PostgreSQL (база данных)
- **Документация ЛР1:**
  - [Заявка на тему (project-proposal.md)](docs/project-proposal.md)
  - [Техническое задание и требования (lab-01-requirements.md)](docs/lab-01-requirements.md)
- **Документация ЛР2:**
  - [Архитектура веб-ИС (architecture.md)](docs/architecture.md)
  - [Модель данных и ER-диаграмма (data-model.md)](docs/data-model.md)
  - [Контракт REST API (api-contract.md)](docs/api-contract.md)
  - [Матрица трассировки требований (requirements-matrix.md)](docs/requirements-matrix.md)
  - [Отчет по ЛР2 (reports/lab-02.md)](docs/reports/lab-02.md)
- **Документация ЛР4:**
  - [Отчет по декомпозиции и маршрутам (reports/lab-04.md)](docs/reports/lab-04.md)
- **Документация ЛР5:**
  - [Отчет по форме и состоянию в памяти (reports/lab-05.md)](docs/reports/lab-05.md)
- **Документация ЛР6:**
  - [Отчет по клиенту API, mock и состояниям UI (reports/lab-06.md)](docs/reports/lab-06.md)
- **Документация ЛР7:**
  - [Отчет по каркасу ASP.NET Core Web API (reports/lab-07.md)](docs/reports/lab-07.md)
- **Документация ЛР8:**
  - [Отчет по REST API талонов очереди (reports/lab-08.md)](docs/reports/lab-08.md)
  - [Коллекция Postman для тестирования API (api-collection/tickets.postman_collection.json)](docs/api-collection/tickets.postman_collection.json)
- **Документация ЛР9:**
  - [Отчет по проектированию PostgreSQL и SQL (reports/lab-09.md)](docs/reports/lab-09.md)
  - [DDL-схема базы данных (db/schema.sql)](db/schema.sql)
  - [Тестовые данные (db/seed.sql)](db/seed.sql)
  - [Аналитические запросы (db/queries.sql)](db/queries.sql)
- **Документация ЛР10:**
  - [Отчет по EF Core и персистентности в PostgreSQL (reports/lab-10.md)](docs/reports/lab-10.md)
  - [Класс контекста БД (backend/Data/AppDbContext.cs)](backend/Data/AppDbContext.cs)
  - [Миграции EF Core (backend/Migrations/)](backend/Migrations/)
- **Документация ЛР11:**
  - [Матрица ролей и прав доступа (role-matrix.md)](docs/role-matrix.md)
  - [Отчет по входу и правам (reports/lab-11.md)](docs/reports/lab-11.md)
- **Документация ЛР12:**
  - [Протокол сквозной приемочной проверки (acceptance-check.md)](docs/acceptance-check.md)
  - [Реестр известных дефектов и ограничений (known-defects.md)](docs/known-defects.md)
  - [Отчет по сквозной интеграции стенда (reports/lab-12.md)](docs/reports/lab-12.md)
- **Документация ЛР13:**
  - [Чек-лист предзащиты и 7-минутный регламент (predefense-check.md)](docs/predefense-check.md)
  - [Пояснительная записка к курсовой работе (kursovaya-zapiska.md)](docs/kursovaya-zapiska.md)
  - [Отчет по предзащите курсового проекта (reports/lab-13.md)](docs/reports/lab-13.md)

---

## Преподаватель
- **GitHub:** [@martitrofan](https://github.com/martitrofan)

---

## Инструкция по развертыванию базы данных (PostgreSQL, ЛР9–ЛР13)
Для инициализации схемы и загрузки тестовых данных в СУБД PostgreSQL выполните:

```bash
# Создание базы данных (если не создана)
createdb mfc_queue_db

# Применение схемы таблиц, ключей, ограничений CHECK и индексов (ЛР9)
psql -d mfc_queue_db -f db/schema.sql

# Наполнение тестовыми данными (все 4 статуса очереди)
psql -d mfc_queue_db -f db/seed.sql

# Запуск обязательных проверочных запросов (фильтр, JOIN, GROUP BY)
psql -d mfc_queue_db -f db/queries.sql
```

В ЛР10 база данных синхронизируется через Entity Framework Core:
```bash
cd backend
dotnet ef database update
```

> **Важно:** Пароли и локальные параметры подключения хранятся в `user-secrets` или переменных среды и не коммитятся в Git.

---

## Инструкция по запуску серверной части (ASP.NET Core Web API, ЛР7–ЛР10)
Для воспроизводимого запуска бэкенда выполните в терминале:

```bash
cd backend
dotnet restore
dotnet run
```

Параметры и адреса запущенного сервиса:
- **Базовый адрес API:** `http://localhost:5000`
- **Документация Swagger UI:** `http://localhost:5000/swagger`
- **Проверка доступности процесса:** `http://localhost:5000/health` (возвращает `200 OK` и статус `Healthy`)
- **Информация о приложении:** `http://localhost:5000/info`

### Маршруты REST API главного ресурса (`Tickets`):
- `GET /api/tickets` — получение списка всех талонов из PostgreSQL (`200 OK`, при пустом списке возвращает `[]`);
- `GET /api/tickets/{id}` — получение одного талона по ID (`200 OK`, если не найден — `404 Not Found`);
- `POST /api/tickets` — создание талона (`201 Created` со статусом `New`, персистентное сохранение в БД);
- `PATCH /api/tickets/{id}/assignee` — назначение оператора окна (`200 OK`, `400`, `404`, `409 Conflict`);
- `PATCH /api/tickets/{id}/status` — смена статуса (`200 OK`, `400`, `404`, `409 Conflict` при попытке перевести в `InProgress` без назначенного оператора).

> **Важные замечания (ЛР10):**
> 1. Данные заявок персистентно сохраняются в СУБД PostgreSQL через `AppDbContext` и сохраняются между перезапусками процесса API (рестарт-тест подтвержден).
> 2. Готовая коллекция для Postman находится в [docs/api-collection/tickets.postman_collection.json](docs/api-collection/tickets.postman_collection.json).
> 3. При возникновении непредвиденных исключений клиенту возвращается безопасный `ProblemDetails` (500) без stack trace; в серверных логах фиксируется краткая запись `CreateTicket failed; siteId={id}; error={type}`.

---

## Инструкция по запуску клиентской части (Vue 3, ЛР3–ЛР6)
Для воспроизводимого запуска интерфейса на Vue 3 выполните в терминале:

```bash
cd frontend
npm install
npm run dev
```

После запуска откройте в браузере адрес локального сервера Vite: **`http://localhost:5173`**.

В приложении подключен `vue-router` со сквозной шапкой `AppHeader` и тремя маршрутами:
1. **`http://localhost:5173/`** — Реестр талонов (`TicketList.vue` + `TicketTable.vue`). Реализованы 4 состояния UI: загрузка со спиннером (`loading`), пустой список (`empty`), отображение данных (`data`) и обработка ошибок (`error`).
2. **`http://localhost:5173/new`** — Регистрация талона (`TicketNew.vue`). Запрос отправляется через сервисный модуль `api/tickets.js`, кнопка и поля блокируются на время отправки для защиты от двойного клика, `id` и `number` формируются на сервере/API.
3. **`http://localhost:5173/login`** — Вход сотрудника (`Login.vue`).

Конфигурация адреса API задается в `frontend/.env` (образец в `frontend/.env.example`). По умолчанию включен Mock API (`USE_MOCK = true`) с задержкой 500 мс.

---

## Структура репозитория (семестр 1)
- `README.md` — информация об авторе и проекте
- `.gitignore` — исключения Git (Node.js, .NET / Visual Studio)
- `docs/` — документация, ТЗ и отчетные материалы (начиная с ЛР1)
- `frontend/` — клиентская часть на Vue 3
- `backend/` — серверная часть на ASP.NET Core Web API
