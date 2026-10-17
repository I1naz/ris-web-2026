<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()

const loginForm = ref({
  username: '',
  password: ''
})

function handleLogin() {
  alert(`Выполнен вход сотрудника: ${loginForm.value.username || 'Администратор зала'}`)
  router.push('/')
}

function handleBack() {
  router.push('/')
}
</script>

<template>
  <section class="screen-section login-section">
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
        <button type="button" class="btn btn-secondary" @click="handleBack">Назад к очереди</button>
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

.form-group input {
  padding: 10px 12px;
  border: 1px solid #cbd5e1;
  border-radius: 6px;
  font-size: 0.95rem;
  font-family: inherit;
  transition: border-color 0.15s;
}

.form-group input:focus {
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
