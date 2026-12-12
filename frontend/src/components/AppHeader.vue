<script setup>
import { useRouter } from 'vue-router'
import { currentUserState, setCurrentUser } from '../api/authStore'

const router = useRouter()

function onLogout() {
  setCurrentUser(null)
  router.push('/login')
}
</script>

<template>
  <header class="header">
    <div class="top-bar">
      <div class="brand">
        <h1>ИС Управления приемом граждан МФЦ</h1>
        <p class="subtitle">Учебная система электронной очереди (РИС и Web, КГЭУ)</p>
      </div>

      <!-- Виджет профиля текущего пользователя -->
      <div class="auth-widget">
        <template v-if="currentUserState">
          <div class="user-badge">
            <span class="user-avatar">👤</span>
            <div class="user-info">
              <span class="user-name">{{ currentUserState.fullName }}</span>
              <span class="user-role">
                {{ currentUserState.role === 'Registrar' ? 'Регистратор зала' : `Оператор окна #${currentUserState.windowNumber}` }}
              </span>
            </div>
          </div>
          <button @click="onLogout" class="btn-logout" title="Выйти из аккаунта">
            Выйти
          </button>
        </template>
        <template v-else>
          <div class="guest-badge">
            <span class="guest-text">Гостевой режим (Терминал)</span>
            <router-link to="/login" class="btn-login-link">Вход сотрудника</router-link>
          </div>
        </template>
      </div>
    </div>

    <nav class="nav-links">
      <router-link to="/" class="nav-link" active-class="active" exact-active-class="active">
        📋 Табло / Реестр талонов
      </router-link>
      <router-link to="/new" class="nav-link" active-class="active">
        🎫 + Выдать талон
      </router-link>
      <router-link v-if="!currentUserState" to="/login" class="nav-link" active-class="active">
        🔑 Авторизация
      </router-link>
    </nav>
  </header>
</template>

<style scoped>
.header {
  border-bottom: 2px solid #e2e8f0;
  padding-bottom: 16px;
  margin-bottom: 24px;
}

.top-bar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-wrap: wrap;
  gap: 16px;
}

.brand h1 {
  font-size: 1.55rem;
  margin: 0 0 4px 0;
  color: #0f172a;
}

.subtitle {
  margin: 0;
  color: #64748b;
  font-size: 0.9rem;
}

.auth-widget {
  display: flex;
  align-items: center;
  gap: 12px;
  background: #f8fafc;
  padding: 6px 14px;
  border-radius: 8px;
  border: 1px solid #e2e8f0;
}

.user-badge {
  display: flex;
  align-items: center;
  gap: 8px;
}

.user-avatar {
  font-size: 1.4rem;
}

.user-info {
  display: flex;
  flex-direction: column;
}

.user-name {
  font-size: 0.9rem;
  font-weight: 600;
  color: #1e293b;
}

.user-role {
  font-size: 0.75rem;
  color: #2563eb;
  font-weight: 500;
}

.btn-logout {
  background: #fee2e2;
  color: #991b1b;
  border: 1px solid #fecaca;
  padding: 5px 12px;
  border-radius: 6px;
  font-size: 0.8rem;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.15s ease;
}

.btn-logout:hover {
  background: #fca5a5;
}

.guest-badge {
  display: flex;
  align-items: center;
  gap: 10px;
}

.guest-text {
  font-size: 0.85rem;
  color: #64748b;
}

.btn-login-link {
  background: #2563eb;
  color: white;
  padding: 5px 12px;
  border-radius: 6px;
  font-size: 0.85rem;
  text-decoration: none;
  font-weight: 500;
}

.btn-login-link:hover {
  background: #1d4ed8;
}

.nav-links {
  display: flex;
  gap: 10px;
  margin-top: 18px;
}

.nav-link {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 8px 16px;
  border: 1px solid #cbd5e1;
  background-color: #ffffff;
  border-radius: 6px;
  text-decoration: none;
  font-size: 0.95rem;
  font-weight: 500;
  color: #334155;
  transition: all 0.15s ease;
}

.nav-link:hover {
  background-color: #f1f5f9;
  border-color: #94a3b8;
}

.nav-link.active {
  background-color: #2563eb;
  color: #ffffff;
  border-color: #2563eb;
}
</style>
