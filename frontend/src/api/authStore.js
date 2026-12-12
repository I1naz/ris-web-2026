import { ref } from 'vue'

function getInitialUser() {
  try {
    const raw = localStorage.getItem('mfc_user')
    return raw ? JSON.parse(raw) : null
  } catch (_) {
    return null
  }
}

// Реактивное общее состояние текущего пользователя для всех компонентов
export const currentUserState = ref(getInitialUser())

export function setCurrentUser(user) {
  if (user) {
    localStorage.setItem('mfc_user', JSON.stringify(user))
    currentUserState.value = user
  } else {
    localStorage.removeItem('mfc_user')
    localStorage.removeItem('mfc_token')
    currentUserState.value = null
  }
}
