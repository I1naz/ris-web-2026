<script setup>
import { ref, onMounted } from 'vue'
import { getTickets, setForce500 } from '../api/tickets'
import TicketTable from '../components/TicketTable.vue'

// Единственное состояние UI для исключения одновременного показа:
// 'loading' | 'empty' | 'data' | 'error'
const uiState = ref('loading')
const tickets = ref([])
const errorMessage = ref('')
const test500Active = ref(false)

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
        <!-- Кнопка учебного тестирования ошибки 500 для ЛР6 -->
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
      <TicketTable :items="tickets" />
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

.btn-test {
  padding: 6px 12px;
  font-size: 0.8rem;
  font-weight: 600;
  border-radius: 6px;
  border: 1px dashed #cbd5e1;
  background: #f8fafc;
  color: #64748b;
  cursor: pointer;
  transition: all 0.15s ease;
}

.btn-test:hover {
  background: #fee2e2;
  border-color: #ef4444;
  color: #dc2626;
}

.btn-test.active {
  background: #fee2e2;
  border-color: #ef4444;
  color: #b91c1c;
}

.badge {
  background: #f1f5f9;
  color: #475569;
  padding: 4px 10px;
  border-radius: 12px;
  font-size: 0.85rem;
  font-weight: 600;
}

.state-container {
  padding: 48px 16px;
  text-align: center;
  background-color: #f8fafc;
  border-radius: 8px;
  border: 1px dashed #cbd5e1;
}

.loading-state p {
  color: #64748b;
  font-weight: 500;
  margin-top: 12px;
}

.spinner {
  width: 36px;
  height: 36px;
  margin: 0 auto;
  border: 3px solid #e2e8f0;
  border-top-color: #2563eb;
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}

.empty-title {
  font-size: 1.15rem;
  font-weight: 600;
  color: #334155;
  margin-bottom: 4px;
}

.empty-subtitle {
  color: #64748b;
  margin-bottom: 20px;
}

.error-state {
  border-color: #fca5a5;
  background-color: #fef2f2;
}

.error-icon {
  font-size: 2rem;
  margin-bottom: 8px;
}

.error-title {
  font-size: 1.15rem;
  font-weight: 600;
  color: #991b1b;
  margin-bottom: 6px;
}

.error-detail {
  color: #b91c1c;
  margin-bottom: 20px;
}

.btn {
  padding: 10px 18px;
  border-radius: 6px;
  font-size: 0.95rem;
  font-weight: 600;
  cursor: pointer;
  border: none;
  text-decoration: none;
  display: inline-block;
  transition: background-color 0.15s;
}

.btn-primary {
  background-color: #2563eb;
  color: #ffffff;
}

.btn-primary:hover {
  background-color: #1d4ed8;
}
</style>
