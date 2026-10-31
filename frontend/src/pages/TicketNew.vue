<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { createTicket } from '../api/tickets'

const router = useRouter()

const form = ref({
  title: '',
  siteId: null,
  description: ''
})

const errors = ref({
  title: '',
  siteId: '',
  description: '',
  general: ''
})

// Флаг блокировки повторной отправки (Защита от двойного клика, Шаг F)
const isSubmitting = ref(false)

async function onCreate() {
  // Ранний выход, если запрос уже обрабатывается
  if (isSubmitting.value) return

  errors.value = { title: '', siteId: '', description: '', general: '' }
  let isValid = true

  const trimmedTitle = form.value.title ? form.value.title.trim() : ''
  const trimmedDesc = form.value.description ? form.value.description.trim() : ''

  // Клиентская валидация
  if (!trimmedTitle || trimmedTitle.length < 5 || trimmedTitle.length > 80) {
    errors.value.title = 'Тема / ФИО: от 5 до 80 символов.'
    isValid = false
  }

  if (
    form.value.siteId === null ||
    form.value.siteId === '' ||
    typeof form.value.siteId !== 'number' ||
    form.value.siteId <= 0
  ) {
    errors.value.siteId = 'Номер услуги (siteId): целое положительное число (> 0).'
    isValid = false
  }

  if (!trimmedDesc || trimmedDesc.length < 10 || trimmedDesc.length > 500) {
    errors.value.description = 'Описание / примечание: от 10 до 500 символов.'
    isValid = false
  }

  if (!isValid) return

  try {
    isSubmitting.value = true

    // Вызов функции API-клиента: сервер формирует id, number и status New
    const createdTicket = await createTicket({
      title: trimmedTitle,
      siteId: form.value.siteId,
      description: trimmedDesc
    })

    console.log('Успешно создан талон через API:', createdTicket)

    // Очистка формы и переход к списку
    form.value = { title: '', siteId: null, description: '' }
    router.push('/')
  } catch (err) {
    // Обработка отказов согласно спецификации ЛР6 (Шаг G)
    if (err.isNetworkError) {
      errors.value.general = 'Нет связи с сервером (Network Error): сервер недоступен.'
    } else if (err.status === 400) {
      errors.value.general = `Проверьте поля формы (Ошибка 400): ${err.message}`
    } else if (err.status === 500) {
      errors.value.general = 'Сервер не смог обработать запрос (Внутренняя ошибка 500).'
    } else {
      errors.value.general = err.message || 'Ошибка при отправке запроса.'
    }
  } finally {
    // Обязательное снятие флага блокировки в блоке finally
    isSubmitting.value = false
  }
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

    <!-- Общее сообщение об ошибке API -->
    <div v-if="errors.general" class="api-error-banner">
      {{ errors.general }}
    </div>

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
          :disabled="isSubmitting"
          autofocus
        />
        <span v-if="errors.title" class="error-message">{{ errors.title }}</span>
      </div>

      <!-- Поле 2: siteId -->
      <div class="form-group" :class="{ 'has-error': errors.siteId }">
        <label for="siteId">Номер услуги из справочника (siteId, число > 0)</label>
        <input
          id="siteId"
          name="siteId"
          v-model.number="form.siteId"
          type="number"
          placeholder="Например: 3"
          min="1"
          :disabled="isSubmitting"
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
          :disabled="isSubmitting"
        ></textarea>
        <span v-if="errors.description" class="error-message">{{ errors.description }}</span>
      </div>

      <div class="form-actions">
        <!-- Кнопка блокируется на время отправки запроса (:disabled="isSubmitting") -->
        <button
          type="submit"
          class="btn btn-primary"
          :disabled="isSubmitting"
        >
          {{ isSubmitting ? 'Регистрация в системе…' : 'Зарегистрировать талон' }}
        </button>
        <button
          type="button"
          class="btn btn-secondary"
          :disabled="isSubmitting"
          @click="onCancel"
        >
          Отмена
        </button>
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

.api-error-banner {
  background-color: #fef2f2;
  border: 1px solid #f87171;
  color: #b91c1c;
  padding: 12px 14px;
  border-radius: 6px;
  font-size: 0.95rem;
  font-weight: 500;
  margin-bottom: 20px;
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

.form-group input:disabled,
.form-group textarea:disabled {
  background-color: #f1f5f9;
  cursor: not-allowed;
  opacity: 0.7;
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
  transition: all 0.15s;
}

.btn-primary {
  background-color: #2563eb;
  color: #ffffff;
}

.btn-primary:hover:not(:disabled) {
  background-color: #1d4ed8;
}

.btn-primary:disabled {
  background-color: #93c5fd;
  cursor: not-allowed;
}

.btn-secondary {
  background-color: #e2e8f0;
  color: #334155;
}

.btn-secondary:hover:not(:disabled) {
  background-color: #cbd5e1;
}

.btn-secondary:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}
</style>
