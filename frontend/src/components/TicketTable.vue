<script setup>
import { computed } from 'vue'
import { getCurrentUser } from '../api/tickets'

const props = defineProps({
  items: {
    type: Array,
    required: true
  }
})

const emit = defineEmits(['status-changed', 'assignee-changed'])

const currentUser = computed(() => getCurrentUser())

const operators = [
  { id: 2, name: 'Окно #3 (Каримов Р. Р.)' },
  { id: 3, name: 'Окно #5 (Фахрутдинова Л. И.)' }
]

function getStatusLabel(status) {
  switch (status) {
    case 'New': return 'В очереди (New)'
    case 'InProgress': return 'Идет прием (InProgress)'
    case 'Closed': return 'Обслужен (Closed)'
    case 'Cancelled': return 'Не явился (Cancelled)'
    default: return status
  }
}

function onAssign(item, event) {
  const newUserId = event.target.value
  emit('assignee-changed', { id: item.id, assigneeUserId: newUserId ? Number(newUserId) : null })
}

function changeStatus(item, newStatus) {
  emit('status-changed', { id: item.id, status: newStatus })
}
</script>

<template>
  <table class="tickets-table">
    <thead>
      <tr>
        <th>Номер</th>
        <th>Заявитель / Тема</th>
        <th>Услуга</th>
        <th>Окно приема (Оператор)</th>
        <th>Статус</th>
        <th class="action-col">Действия оператора</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="item in items" :key="item.id">
        <td class="ticket-number"><strong>{{ item.number }}</strong></td>
        <td>{{ item.title }}</td>
        <td class="site-cell">Услуга #{{ item.siteId }}</td>

        <!-- Назначение окна приема -->
        <td>
          <select 
            :value="item.assigneeUserId || ''" 
            @change="onAssign(item, $event)"
            class="window-select"
            :disabled="item.status === 'Closed' || item.status === 'Cancelled'"
          >
            <option value="">— Не назначено —</option>
            <option v-for="op in operators" :key="op.id" :value="op.id">
              {{ op.name }}
            </option>
          </select>
        </td>

        <!-- Статус -->
        <td>
          <span :class="['status-pill', item.status]">
            {{ getStatusLabel(item.status) }}
          </span>
        </td>

        <!-- Кнопки вызова и смены статуса (ЛР8, ЛР11, ЛР12) -->
        <td class="action-cell">
          <!-- Если талон ожидает в очереди -->
          <template v-if="item.status === 'New'">
            <button 
              @click="changeStatus(item, 'InProgress')" 
              class="btn-act btn-call"
              :title="!item.assigneeUserId ? 'Сначала назначьте окно' : 'Вызвать гражданина к окну'"
            >
              📢 Вызвать к окну
            </button>
            <button 
              @click="changeStatus(item, 'Cancelled')" 
              class="btn-act btn-cancel"
              title="Гражданин не явился"
            >
              ✖ Неявка
            </button>
          </template>

          <!-- Если гражданин уже на приеме у окна -->
          <template v-else-if="item.status === 'InProgress'">
            <button 
              @click="changeStatus(item, 'Closed')" 
              class="btn-act btn-complete"
              title="Завершить оказание услуги"
            >
              ✔ Завершить прием
            </button>
          </template>

          <!-- Завершенный талон -->
          <template v-else>
            <span class="text-muted">Завершено</span>
          </template>
        </td>
      </tr>
    </tbody>
  </table>
</template>

<style scoped>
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
  vertical-align: middle;
}

.ticket-number {
  color: #2563eb;
  white-space: nowrap;
}

.site-cell {
  color: #64748b;
  white-space: nowrap;
}

.window-select {
  padding: 6px 8px;
  border-radius: 6px;
  border: 1px solid #cbd5e1;
  font-size: 0.85rem;
  background-color: #ffffff;
}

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

.action-col {
  min-width: 220px;
}

.action-cell {
  display: flex;
  gap: 8px;
  align-items: center;
}

.btn-act {
  padding: 6px 12px;
  border-radius: 6px;
  font-size: 0.8rem;
  font-weight: 600;
  cursor: pointer;
  border: none;
  transition: all 0.15s ease;
}

.btn-call {
  background-color: #2563eb;
  color: #ffffff;
}
.btn-call:hover {
  background-color: #1d4ed8;
}

.btn-complete {
  background-color: #16a34a;
  color: #ffffff;
}
.btn-complete:hover {
  background-color: #15803d;
}

.btn-cancel {
  background-color: #f1f5f9;
  color: #64748b;
  border: 1px solid #cbd5e1;
}
.btn-cancel:hover {
  background-color: #fee2e2;
  color: #dc2626;
  border-color: #fca5a5;
}

.text-muted {
  font-size: 0.85rem;
  color: #94a3b8;
}
</style>
