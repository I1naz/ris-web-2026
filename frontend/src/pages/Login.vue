<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { setCurrentUser } from '../api/authStore'

const router = useRouter()

const form = ref({
  login: '',
  password: ''
})

const error = ref('')
const isLoading = ref(false)

async function onLogin() {
  error.value = ''
  if (!form.value.login || !form.value.password) {
    error.value = 'Заполните логин и пароль.'
    return
  }

  isLoading.value = true

  // Если включен Mock-режим (VITE_USE_MOCK=true), аутентификация работает локально без БД
  const isMock = import.meta.env.VITE_USE_MOCK === 'true'
  if (isMock) {
    setTimeout(() => {
      const users = {
        'kiosk_admin': { id: 1, login: 'kiosk_admin', fullName: 'Администратор зала', role: 'Registrar', windowNumber: null, pass: 'Registrar2026!' },
        'operator_01': { id: 2, login: 'operator_01', fullName: 'Каримов Р. Р.', role: 'Operator', windowNumber: 3, pass: 'Operator2026!' },
        'operator_02': { id: 3, login: 'operator_02', fullName: 'Фахрутдинова Л. И.', role: 'Operator', windowNumber: 5, pass: 'Operator2026!' }
      }

      const found = users[form.value.login]
      if (found && found.pass === form.value.password) {
        localStorage.setItem('mfc_token', 'mock_jwt_token_demo_2026')
        setCurrentUser({
          id: found.id,
          login: found.login,
          fullName: found.fullName,
          role: found.role,
          windowNumber: found.windowNumber
        })
        isLoading.value = false
        router.push('/')
      } else {
        isLoading.value = false
        error.value = 'Неверный логин или пароль.'
      }
    }, 400)
    return
  }

  try {
    const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
    const res = await fetch(`${baseUrl}/api/auth/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(form.value)
    })

    if (!res.ok) {
      if (res.status === 401) {
        error.value = 'Неверный логин или пароль.'
      } else {
        error.value = `Ошибка сервера (${res.status}).`
      }
      return
    }

    const data = await res.json()
    // Сохранение токена и роли в localStorage
    localStorage.setItem('mfc_token', data.token)
    localStorage.setItem('mfc_user', JSON.stringify({
      id: data.userId,
      login: data.login,
      fullName: data.fullName,
      role: data.role,
      windowNumber: data.windowNumber
    }))

    // Переход к очереди
    router.push('/')
  } catch (err) {
    error.value = 'Нет связи с сервером аутентификации.'
  } finally {
    isLoading.value = false
  }
}
</script>

<template>
  <section class="screen-section">
    <div class="login-card">
      <h2>Авторизация сотрудника МФЦ</h2>
      <p class="subtitle">Введите учетные данные оператора или регистратора</p>

      <div v-if="error" class="error-banner">{{ error }}</div>

      <form @submit.prevent="onLogin">
        <div class="form-group">
          <label for="login">Логин</label>
          <input
            id="login"
            v-model="form.login"
            type="text"
            placeholder="Например: kiosk_admin или operator_01"
            :disabled="isLoading"
            autofocus
          />
        </div>

        <div class="form-group">
          <label for="password">Пароль</label>
          <input
            id="password"
            v-model="form.password"
            type="password"
            placeholder="••••••••"
            :disabled="isLoading"
          />
        </div>

        <button type="submit" class="btn btn-primary" :disabled="isLoading">
          {{ isLoading ? 'Проверка данных…' : 'Войти в систему' }}
        </button>
      </form>

      <div class="demo-hints">
        <p><strong>Учебные учетные записи:</strong></p>
        <ul>
          <li><code>kiosk_admin</code> / <code>Registrar2026!</code> (Регистратор)</li>
          <li><code>operator_01</code> / <code>Operator2026!</code> (Оператор окна 3)</li>
          <li><code>operator_02</code> / <code>Operator2026!</code> (Оператор окна 5)</li>
        </ul>
      </div>
    </div>
  </section>
</template>

<style scoped>
.screen-section {
  display: flex;
  justify-content: center;
  padding: 40px 16px;
}

.login-card {
  width: 100%;
  max-width: 440px;
  background: #ffffff;
  padding: 32px;
  border-radius: 8px;
  border: 1px solid #e2e8f0;
  box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.05);
}

.login-card h2 {
  margin: 0 0 6px 0;
  font-size: 1.35rem;
  color: #1e293b;
}

.subtitle {
  color: #64748b;
  font-size: 0.9rem;
  margin: 0 0 20px 0;
}

.error-banner {
  background: #fef2f2;
  border: 1px solid #f87171;
  color: #b91c1c;
  padding: 10px 12px;
  border-radius: 6px;
  font-size: 0.9rem;
  margin-bottom: 16px;
}

.form-group {
  margin-bottom: 16px;
  display: flex;
  flex-direction: column;
}

.form-group label {
  font-size: 0.85rem;
  font-weight: 600;
  margin-bottom: 6px;
  color: #334155;
}

.form-group input {
  padding: 10px 12px;
  border: 1px solid #cbd5e1;
  border-radius: 6px;
  font-size: 0.95rem;
}

.form-group input:focus {
  outline: none;
  border-color: #2563eb;
  box-shadow: 0 0 0 3px rgba(37, 99, 235, 0.15);
}

.btn {
  width: 100%;
  padding: 10px;
  border-radius: 6px;
  font-size: 0.95rem;
  font-weight: 600;
  cursor: pointer;
  border: none;
  background-color: #2563eb;
  color: #ffffff;
}

.btn:hover:not(:disabled) {
  background-color: #1d4ed8;
}

.btn:disabled {
  background-color: #93c5fd;
  cursor: not-allowed;
}

.demo-hints {
  margin-top: 24px;
  padding-top: 16px;
  border-top: 1px dashed #cbd5e1;
  font-size: 0.8rem;
  color: #64748b;
}

.demo-hints p {
  margin: 0 0 6px 0;
}

.demo-hints ul {
  margin: 0;
  padding-left: 18px;
}

.demo-hints code {
  background: #f1f5f9;
  padding: 2px 4px;
  border-radius: 4px;
  color: #0f172a;
}
</style>
