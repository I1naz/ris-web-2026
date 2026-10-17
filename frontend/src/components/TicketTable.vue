<script setup>
// Props: таблица получает данные сверху через props и не хранит собственного состояния
defineProps({
  items: {
    type: Array,
    required: true
  }
})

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
  <table class="tickets-table">
    <thead>
      <tr>
        <th>Номер</th>
        <th>Заявитель / Тема</th>
        <th>Услуга (siteId)</th>
        <th>Статус</th>
        <th>Описание / Примечание</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="item in items" :key="item.id">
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
</style>
