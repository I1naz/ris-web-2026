<script setup>
// Компонент шапки с навигационными ссылками router-link
</script>

<template>
  <header class="header">
    <div class="header-content">
      <h1>ИС Управления приемом граждан МФЦ</h1>
      <p class="subtitle">Учебная система электронной очереди (РИС и Web, КГЭУ)</p>
    </div>

    <nav class="nav-links">
      <router-link to="/" class="nav-link" active-class="active" exact-active-class="active">
        Реестр талонов
      </router-link>
      <router-link to="/new" class="nav-link" active-class="active">
        + Выдать талон
      </router-link>
      <router-link to="/login" class="nav-link" active-class="active">
        Вход в систему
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

.header h1 {
  font-size: 1.6rem;
  margin: 0 0 6px 0;
  color: #0f172a;
}

.subtitle {
  margin: 0;
  color: #64748b;
  font-size: 0.95rem;
}

.nav-links {
  display: flex;
  gap: 10px;
  margin-top: 18px;
}

.nav-link {
  display: inline-block;
  padding: 8px 16px;
  border: 1px solid #cbd5e1;
  background-color: #f8fafc;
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
