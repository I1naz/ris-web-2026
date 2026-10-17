<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { items } from '../ticketsStore'

const router = useRouter()

const newTicket = ref({
  title: '',
  siteId: '',
  description: ''
})

function handleCreateTicket() {
  if (!newTicket.value.title || !newTicket.value.siteId || !newTicket.value.description) {
    alert('Пожалуйста, заполните все обязательные поля формы.')
    return
  }

  const generatedId = items.value.length + 1
  const generatedNumber = `TKT-2026-${String(generatedId).padStart(4, '0')}`

  // Добавление в общий shared store
  items.value.unshift({
    id: generatedId,
    number: generatedNumber,
    title: newTicket.value.title,
    siteId: Number(newTicket.value.siteId),
    description: newTicket.value.description,
    status: 'New'
  })

  // Переход на экран списка через роутер
  router.push('/')
}

function handleCancel() {
  router.push('/')
}
</script>

<template>
  <section class="screen-section">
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
        <button type="button" class="btn btn-secondary" @click="handleCancel">Отмена</button>
      </div>
    </form>
  </section>
</template>

<style scoped>
.screen-section {
  width: 100%;
}

.section-header {
  margin-bottom: 20px;
  border-bottom: 1px solid #f1f5f9;
  padding-bottom: 12px;
}

.section-header h2 {
  font-size: 1.25rem;
  margin: 0;
  color: #1e293b;
}

.app-form {
  max-width: 600px;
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
