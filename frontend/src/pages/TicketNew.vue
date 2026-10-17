<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { addItem } from '../ticketsStore'

const router = useRouter()

// Реактивный объект формы согласно требованиям ЛР5
const form = ref({
  title: '',
  siteId: null,
  description: ''
})

// Объект для сообщений об ошибках валидации под полями
const errors = ref({
  title: '',
  siteId: '',
  description: ''
})

// Валидация и обработка отправки формы
function onCreate() {
  // Сброс предыдущих ошибок
  errors.value = { title: '', siteId: '', description: '' }
  let isValid = true

  const trimmedTitle = form.value.title ? form.value.title.trim() : ''
  const trimmedDesc = form.value.description ? form.value.description.trim() : ''

  // 1. Проверка поля title (5–80 символов после trim)
  if (!trimmedTitle || trimmedTitle.length < 5 || trimmedTitle.length > 80) {
    errors.value.title = 'Тема / ФИО: от 5 до 80 символов (пробелы не учитываются).'
    isValid = false
  }

  // 2. Проверка поля siteId (целое число больше нуля)
  if (
    form.value.siteId === null ||
    form.value.siteId === '' ||
    typeof form.value.siteId !== 'number' ||
    !Number.isInteger(form.value.siteId) ||
    form.value.siteId <= 0
  ) {
    errors.value.siteId = 'Номер услуги (siteId): целое положительное число (> 0).'
    isValid = false
  }

  // 3. Проверка поля description (10–500 символов после trim)
  if (!trimmedDesc || trimmedDesc.length < 10 || trimmedDesc.length > 500) {
    errors.value.description = 'Описание / примечание: от 10 до 500 символов.'
    isValid = false
  }

  // Обязательный return при ошибке валидации до вызова addItem
  if (!isValid) {
    return
  }

  // Добавление в общий shared store
  addItem({
    title: trimmedTitle,
    siteId: form.value.siteId,
    description: trimmedDesc
  })

  // Очистка формы
  form.value = { title: '', siteId: null, description: '' }

  // Переход на страницу списка талонов
  router.push('/')
}

function onCancel() {
  router.push('/')
}
</script>

<template>
  <section class="screen-section">
    <div class="section-header">
      <h2>Регистрация нового талона на прием</h2>
    </div>

    <!-- Семантическая форма с директивой @submit.prevent -->
    <form class="app-form" @submit.prevent="onCreate">
      <!-- Поле 1: title -->
      <div class="form-group" :class="{ 'has-error': errors.title }">
        <label for="title">ФИО заявителя / Тема обращения (5–80 символов)</label>
        <input
          id="title"
          name="title"
          v-model="form.title"
          type="text"
          placeholder="Например: Иванов И. И. / Замена паспорта"
          autofocus
        />
        <span v-if="errors.title" class="error-message">{{ errors.title }}</span>
      </div>

      <!-- Поле 2: siteId с модификатором v-model.number -->
      <div class="form-group" :class="{ 'has-error': errors.siteId }">
        <label for="siteId">Номер услуги из справочника (siteId, число > 0)</label>
        <input
          id="siteId"
          name="siteId"
          v-model.number="form.siteId"
          type="number"
          placeholder="Например: 3"
          min="1"
        />
        <span v-if="errors.siteId" class="error-message">{{ errors.siteId }}</span>
      </div>

      <!-- Поле 3: description -->
      <div class="form-group" :class="{ 'has-error': errors.description }">
        <label for="description">Описание / Примечания к приему (10–500 символов)</label>
        <textarea
          id="description"
          name="description"
          v-model="form.description"
          rows="4"
          placeholder="Укажите цель визита, наличие пакета документов или льготную категорию..."
        ></textarea>
        <span v-if="errors.description" class="error-message">{{ errors.description }}</span>
      </div>

      <div class="form-actions">
        <button type="submit" class="btn btn-primary">Зарегистрировать талон</button>
        <button type="button" class="btn btn-secondary" @click="onCancel">Отмена</button>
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

.form-group.has-error input,
.form-group.has-error textarea {
  border-color: #ef4444;
}

.error-message {
  color: #dc2626;
  font-size: 0.85rem;
  margin-top: 4px;
  font-weight: 500;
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
