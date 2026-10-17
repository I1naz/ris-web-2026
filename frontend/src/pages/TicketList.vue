<script setup>
import { items } from '../ticketsStore'
import TicketTable from '../components/TicketTable.vue'
</script>

<template>
  <section class="screen-section">
    <div class="section-header">
      <h2>Текущая электронная очередь талонов</h2>
      <span class="badge">Всего талонов: {{ items.length }}</span>
    </div>

    <!-- Таблица получает данные сверху через props -->
    <TicketTable :items="items" />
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

.badge {
  background: #f1f5f9;
  color: #475569;
  padding: 4px 10px;
  border-radius: 12px;
  font-size: 0.85rem;
  font-weight: 600;
}
</style>
