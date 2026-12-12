<script setup>
import { ref, onMounted } from 'vue'
import { getTickets, assignTicket, updateTicketStatus, setForce500 } from '../api/tickets'
import TicketTable from '../components/TicketTable.vue'

// Единственное состояние UI: 'loading' | 'empty' | 'data' | 'error'
const uiState = ref('loading')
const tickets = ref([])
const errorMessage = ref('')
const test500Active = ref(false)
const actionNotice = ref('')

async function fetchTicketsList() {
  uiState.value = 'loading'
  errorMessage.value = ''

  try {
    const data = await getTickets()
    tickets.value = data

    if (!data || data.length === 0) {
      uiState.value = 'empty'
    } else {
      uiState.value = 'data'
    }
  } catch (err) {
    uiState.value = 'error'
    if (err.isNetworkError) {
      errorMessage.value = 'Нет связи с сервером: сетевое соединение недоступно или сервер не запущен.'
    } else if (err.status === 500) {
      errorMessage.value = 'Сервер не смог обработать запрос (Внутренняя ошибка 500).'
    } else if (err.status === 400) {
      errorMessage.value = 'Некорректный запрос (Ошибка 400): проверьте параметры.'
    } else {
      errorMessage.value = err.message || 'Произошла непредвиденная ошибка.'
    }
  }
}

async function onAssigneeChanged({ id, assigneeUserId }) {
  actionNotice.value = ''
  try {
    await assignTicket(id, assigneeUserId)
    await fetchTicketsList()
    showNotice(`Окно приема для талона #${id} успешно сохранено!`)
  } catch (err) {
    alert(err.message)
  }
}

async function onStatusChanged({ id, status }) {
  actionNotice.value = ''
  try {
    await updateTicketStatus(id, status)
    await fetchTicketsList()
    showNotice(`Статус талона #${id} успешно изменен!`)
  } catch (err) {
    alert(err.message)
  }
}

function showNotice(text) {
  actionNotice.value = text
  setTimeout(() => {
    if (actionNotice.value === text) actionNotice.value = ''
  }, 3500)
}

function toggleTest500() {
  test500Active.value = !test500Active.value
  setForce500(test500Active.value)
  fetchTicketsList()
}

onMounted(() => {
  fetchTicketsList()
})
</script>

<template>
  <section class="screen-section">
    <div class="section-header">
      <h2>Текущая электронная очередь талонов</h2>
      <div class="header-actions">
        <button
          type="button"
          class="btn-test"
          :class="{ active: test500Active }"
          @click="toggleTest500"
        >
          {{ test500Active ? 'Отключить тест 500' : 'Спровоцировать ошибку 500' }}
        </button>
        <span v-if="uiState === 'data'" class="badge">Всего талонов: {{ tickets.length }}</span>
      </div>
    </div>

    <!-- Уведомление об успешном вызове -->
    <div v-if="actionNotice" class="notice-banner">
      {{ actionNotice }}
    </div>

    <!-- 1. Состояние: ЗАГРУЗКА (loading) -->
    <div v-if="uiState === 'loading'" class="state-container loading-state">
      <div class="spinner"></div>
      <p>Загрузка данных очереди с сервера…</p>
    </div>

    <!-- 2. Состояние: ПУСТОЙ СПИСОК (empty) -->
    <div v-else-if="uiState === 'empty'" class="state-container empty-state">
      <p class="empty-title">Записей пока нет</p>
      <p class="empty-subtitle">В данный момент активных талонов в очереди не зарегистрировано.</p>
      <router-link to="/new" class="btn btn-primary">+ Выдать первый талон</router-link>
    </div>

    <!-- 3. Состояние: ОШИБКА (error) -->
    <div v-else-if="uiState === 'error'" class="state-container error-state">
      <div class="error-icon">⚠️</div>
      <p class="error-title">Не удалось загрузить данные</p>
      <p class="error-detail">{{ errorMessage }}</p>
      <button type="button" class="btn btn-primary" @click="fetchTicketsList">Повторить попытку</button>
    </div>

    <!-- 4. Состояние: ДАННЫЕ (data) -->
    <div v-else-if="uiState === 'data'">
      <TicketTable 
        :items="tickets" 
        @assignee-changed="onAssigneeChanged"
        @status-changed="onStatusChanged"
      />
    </div>
  </section>
</template>

<style scoped>
.screen-section {
  width: 100%;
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

.header-actions {
  display: flex;
  align-items: center;
  gap: 12px;
}

.notice-banner {
  background-color: #f0fdf4;
  border: 1px solid #bbf7d0;
  color: #166534;
  padding: 10px 14px;
  border-radius: 6px;
  margin-bottom: 16px;
  font-size: 0.9rem;
  font-weight: 500;
}

.badge {
  background-color: #e2e8f0;
  color: #334155;
  font-size: 0.85rem;
  padding: 4px 10px;
  border-radius: 12px;
  font-weight: 600;
}

.btn-test {
  padding: 6px 12px;
  border-radius: 6px;
  border: 1px dashed #cbd5e1;
  background-color: #f8fafc;
  color: #64748b;
  font-size: 0.8rem;
  cursor: pointer;
  transition: all 0.15s ease;
}

.btn-test:hover {
  background-color: #fee2e2;
  border-color: #fca5a5;
  color: #dc2626;
}

.btn-test.active {
  background-color: #ef4444;
  border-color: #dc2626;
  color: #ffffff;
  font-weight: 600;
}

.state-container {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 48px 20px;
  background-color: #f8fafc;
  border: 1px dashed #cbd5e1;
  border-radius: 8px;
  text-align: center;
}

.spinner {
  width: 36px;
  height: 36px;
  border: 3px solid #e2e8f0;
  border-top-color: #2563eb;
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
  margin-bottom: 14px;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}

.empty-title, .error-title {
  font-size: 1.15rem;
  font-weight: 600;
  color: #1e293b;
  margin: 0 0 6px 0;
}

.empty-subtitle, .error-detail {
  font-size: 0.95rem;
  color: #64748b;
  margin: 0 0 18px 0;
}

.error-state {
  background-color: #fff1f2;
  border-color: #fecdd3;
}

.error-icon {
  font-size: 2rem;
  margin-bottom: 8px;
}

.error-title {
  color: #be123c;
}

.error-detail {
  color: #9f1239;
}

.btn {
  display: inline-block;
  padding: 8px 16px;
  border-radius: 6px;
  text-decoration: none;
  font-size: 0.9rem;
  font-weight: 500;
  cursor: pointer;
  border: none;
  transition: all 0.15s ease;
}

.btn-primary {
  background-color: #2563eb;
  color: #ffffff;
}

.btn-primary:hover {
  background-color: #1d4ed8;
}
</style>
