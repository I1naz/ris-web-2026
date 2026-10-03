<script setup>
import { ref } from 'vue'

// Текущий активный экран: 'list' | 'new' | 'login'
const currentScreen = ref('list')

// Тестовые данные очереди талонов МФЦ (согласно ЛР2 и теме ВКР)
// Поля: id (PK), number (человеческий номер), title, siteId (услуга serviceId), description, status
const tickets = ref([
  {
    id: 1,
    number: 'A-101',
    title: 'Галимов Р. М. / Замена паспорта РФ',
    siteId: 3,
    status: 'New',
    description: 'Достижение возраста 45 лет, комплект документов проверен.'
  },
  {
    id: 2,
    number: 'B-204',
    title: 'Николаева Е. С. / Регистрация прав ЕГРН',
    siteId: 1,
    status: 'InProgress',
    description: 'Договор купли-продажи квартиры, пакет на 3 объекта.'
  },
  {
    id: 3,
    number: 'C-012',
    title: 'Васильев А. В. / Справка о несудимости',
    siteId: 5,
    status: 'Closed',
    description: 'Готовый документ выдан заявителю лично под роспись.'
  }
])

// Форма создания нового талона
const newTicket = ref({
  title: '',
  siteId: '',
  description: ''
})

// Форма входа
const loginForm = ref({
  username: '',
  password: ''
})

// Переключение экранов
function setScreen(screen) {
  currentScreen.value = screen
}

// Обработка отправки формы создания
function handleCreateTicket() {
  if (!newTicket.value.title || !newTicket.value.siteId || !newTicket.value.description) {
    alert('Пожалуйста, заполните все обязательные поля формы.')
    return
  }

  const generatedId = tickets.value.length + 1
  const generatedNumber = `TKT-2026-${String(generatedId).padStart(4, '0')}`

  tickets.value.unshift({
    id: generatedId,
    number: generatedNumber,
    title: newTicket.value.title,
    siteId: Number(newTicket.value.siteId),
    description: newTicket.value.description,
    status: 'New'
  })

  // Очистка формы и возврат к списку
  newTicket.value = { title: '', siteId: '', description: '' }
  currentScreen.value = 'list'
}

// Обработка входа (заглушка)
function handleLogin() {
  alert(`Выполнен вход сотрудника: ${loginForm.value.username || 'Администратор зала'}`)
  currentScreen.value = 'list'
}

// Форматирование названий статусов курса
function getStatusLabel(status) {
  switch (status) {
    case 'New': return 'В очереди (New)'
    case 'InProgress': return 'Идет прием (InProgress)'
    case 'Closed': return 'Обслужен (Closed)'
    case 'Cancelled': return 'Не явился (Cancelled)'
    default: return status
  }
}
</script>

<template>
  <div class="app-container">
    <header class="header">
      <div class="header-content">
        <h1>ИС Управления приемом граждан МФЦ</h1>
        <p class="subtitle">Учебная система электронной очереди (РИС и Web, КГЭУ)</p>
      </div>

      <nav class="nav-buttons">
        <button
          type="button"
          :class="{ active: currentScreen === 'list' }"
          @click="setScreen('list')"
        >
          Реестр талонов
        </button>
        <button
          type="button"
          :class="{ active: currentScreen === 'new' }"
          @click="setScreen('new')"
        >
          + Выдать талон
        </button>
        <button
          type="button"
          :class="{ active: currentScreen === 'login' }"
          @click="setScreen('login')"
        >
          Вход в систему
        </button>
      </nav>
    </header>

    <main class="main-content">
      <!-- 1. ЭКРАН СПИСКА (РЕЕСТР ТАЛОНОВ) -->
      <section v-if="currentScreen === 'list'" class="screen-section">
        <div class="section-header">
          <h2>Текущая электронная очередь талонов</h2>
          <span class="badge">Всего талонов: {{ tickets.length }}</span>
        </div>

        <table class="tickets-table">
          <thead>
            <tr>
              <th>Номер</th>
              <th>Заявитель / Тема</th>
              <th>Код услуги (siteId)</th>
              <th>Статус</th>
              <th>Описание / Примечание</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="item in tickets" :key="item.id">
              <td class="ticket-number"><strong>{{ item.number }}</strong></td>
              <td>{{ item.title }}</td>
              <td class="site-cell">Услуга #{{ item.siteId }}</td>
              <td>
                <span :class="['status-pill', item.status]">
                  {{ getStatusLabel(item.status) }}
                </span>
              </td>
              <td class="desc-cell">{{ item.description }}</td>
            </tr>
          </tbody>
        </table>
      </section>

      <!-- 2. ЭКРАН СОЗДАНИЯ (ВЫДАЧА ТАЛОНА) -->
      <section v-else-if="currentScreen === 'new'" class="screen-section">
        <div class="section-header">
          <h2>Регистрация нового талона на прием</h2>
        </div>

        <form class="app-form" @submit.prevent="handleCreateTicket">
          <div class="form-group">
            <label for="title">ФИО заявителя / Тема обращения (5–80 символов)</label>
            <input
              id="title"
              name="title"
              v-model="newTicket.title"
              type="text"
              placeholder="Например: Иванов И. И. / Замена паспорта"
              required
              minlength="5"
              maxlength="80"
              autofocus
            />
          </div>

          <div class="form-group">
            <label for="siteId">Номер услуги из справочника (siteId, число > 0)</label>
            <input
              id="siteId"
              name="siteId"
              v-model.number="newTicket.siteId"
              type="number"
              placeholder="Например: 3"
              required
              min="1"
            />
          </div>

          <div class="form-group">
            <label for="description">Описание / Примечания к приему (10–500 символов)</label>
            <textarea
              id="description"
              name="description"
              v-model="newTicket.description"
              rows="4"
              placeholder="Укажите цель визита, наличие пакета документов или льготную категорию..."
              required
              minlength="10"
              maxlength="500"
            ></textarea>
          </div>

          <div class="form-actions">
            <button type="submit" class="btn btn-primary">Зарегистрировать талон</button>
            <button type="button" class="btn btn-secondary" @click="setScreen('list')">Отмена</button>
          </div>
        </form>
      </section>

      <!-- 3. ЭКРАН ВХОДА (АУТЕНТИФИКАЦИЯ) -->
      <section v-else-if="currentScreen === 'login'" class="screen-section login-section">
        <div class="section-header">
          <h2>Вход в рабочее место сотрудника МФЦ</h2>
        </div>

        <form class="app-form login-form" @submit.prevent="handleLogin">
          <div class="form-group">
            <label for="username">Имя пользователя (логин)</label>
            <input
              id="username"
              name="username"
              v-model="loginForm.username"
              type="text"
              placeholder="Введите логин (например: operator1)"
              required
              autofocus
            />
          </div>

          <div class="form-group">
            <label for="password">Пароль учетной записи</label>
            <input
              id="password"
              name="password"
              v-model="loginForm.password"
              type="password"
              placeholder="Введите пароль"
              required
            />
          </div>

          <div class="form-actions">
            <button type="submit" class="btn btn-primary">Войти в систему</button>
            <button type="button" class="btn btn-secondary" @click="setScreen('list')">Назад к очереди</button>
          </div>
        </form>
      </section>
    </main>
  </div>
</template>

<style scoped>
.app-container {
  max-width: 1000px;
  margin: 0 auto;
  padding: 24px 16px;
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif;
  color: #1e293b;
}

.header {
  border-bottom: 2px solid #e2e8f0;
  padding-bottom: 16px;
  margin-bottom: 24px;
}

.header h1 {
  font-size: 1.6rem;
  margin: 0 0 6px 0;
  color: #0f172a;
}

.subtitle {
  margin: 0;
  color: #64748b;
  font-size: 0.95rem;
}

.nav-buttons {
  display: flex;
  gap: 10px;
  margin-top: 18px;
}

.nav-buttons button {
  padding: 8px 16px;
  border: 1px solid #cbd5e1;
  background-color: #f8fafc;
  border-radius: 6px;
  cursor: pointer;
  font-size: 0.95rem;
  font-weight: 500;
  color: #334155;
  transition: all 0.15s ease;
}

.nav-buttons button:hover {
  background-color: #f1f5f9;
  border-color: #94a3b8;
}

.nav-buttons button.active {
  background-color: #2563eb;
  color: #ffffff;
  border-color: #2563eb;
}

.main-content {
  background: #ffffff;
  border-radius: 8px;
  border: 1px solid #e2e8f0;
  padding: 24px;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.05);
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
  border-bottom: 1px solid #f1f5f9;
  padding-bottom: 12px;
}

.section-header h2 {
  font-size: 1.25rem;
  margin: 0;
  color: #1e293b;
}

.badge {
  background: #f1f5f9;
  color: #475569;
  padding: 4px 10px;
  border-radius: 12px;
  font-size: 0.85rem;
  font-weight: 600;
}

/* Таблица очереди */
.tickets-table {
  width: 100%;
  border-collapse: collapse;
  text-align: left;
  font-size: 0.95rem;
}

.tickets-table th {
  background-color: #f8fafc;
  padding: 12px 14px;
  border-bottom: 2px solid #e2e8f0;
  color: #475569;
  font-weight: 600;
}

.tickets-table td {
  padding: 12px 14px;
  border-bottom: 1px solid #e2e8f0;
}

.ticket-number {
  color: #2563eb;
  white-space: nowrap;
}

.site-cell {
  color: #64748b;
  white-space: nowrap;
}

.desc-cell {
  color: #475569;
  max-width: 320px;
}

/* Плашки статусов курса */
.status-pill {
  display: inline-block;
  padding: 4px 10px;
  border-radius: 12px;
  font-size: 0.8rem;
  font-weight: 600;
  white-space: nowrap;
}

.status-pill.New {
  background-color: #dbeafe;
  color: #1d4ed8;
}

.status-pill.InProgress {
  background-color: #fef3c7;
  color: #b45309;
}

.status-pill.Closed {
  background-color: #dcfce7;
  color: #15803d;
}

.status-pill.Cancelled {
  background-color: #fee2e2;
  color: #b91c1c;
}

/* Формы */
.app-form {
  max-width: 600px;
}

.login-form {
  max-width: 420px;
}

.form-group {
  margin-bottom: 18px;
  display: flex;
  flex-direction: column;
}

.form-group label {
  font-weight: 600;
  font-size: 0.9rem;
  margin-bottom: 6px;
  color: #334155;
}

.form-group input,
.form-group textarea {
  padding: 10px 12px;
  border: 1px solid #cbd5e1;
  border-radius: 6px;
  font-size: 0.95rem;
  font-family: inherit;
  transition: border-color 0.15s;
}

.form-group input:focus,
.form-group textarea:focus {
  outline: none;
  border-color: #2563eb;
  box-shadow: 0 0 0 3px rgba(37, 99, 235, 0.15);
}

.form-actions {
  display: flex;
  gap: 12px;
  margin-top: 24px;
}

.btn {
  padding: 10px 18px;
  border-radius: 6px;
  font-size: 0.95rem;
  font-weight: 600;
  cursor: pointer;
  border: none;
  transition: background-color 0.15s;
}

.btn-primary {
  background-color: #2563eb;
  color: #ffffff;
}

.btn-primary:hover {
  background-color: #1d4ed8;
}

.btn-secondary {
  background-color: #e2e8f0;
  color: #334155;
}

.btn-secondary:hover {
  background-color: #cbd5e1;
}
</style>
