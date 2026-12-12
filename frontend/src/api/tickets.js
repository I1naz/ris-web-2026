import { mockGetTickets, mockCreateTicket, force500, setForce500 } from './mockTickets'

const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

// В ЛР12 Mock отключен: запросы идут напрямую на бэкенд ASP.NET Core :5000
export const USE_MOCK = import.meta.env.VITE_USE_MOCK === 'true'

export { force500, setForce500 }

// Хелпер для получения сохраненного токена авторизации
function getAuthHeaders() {
  const token = localStorage.getItem('mfc_token')
  const headers = {
    'Accept': 'application/json'
  }
  if (token) {
    headers['Authorization'] = `Bearer ${token}`
  }
  return headers
}

/**
 * Получение списка талонов очереди
 */
export async function getTickets() {
  if (USE_MOCK) {
    const res = await mockGetTickets()
    if (!res.ok) {
      const err = new Error(res.error || 'Ошибка сервера при получении данных')
      err.status = res.status
      throw err
    }
    return res.data
  }

  try {
    const response = await fetch(`${baseUrl}/api/tickets`, {
      method: 'GET',
      headers: getAuthHeaders()
    })

    if (!response.ok) {
      const err = new Error(`Сервер ответил ошибкой: ${response.status}`)
      err.status = response.status
      throw err
    }

    return await response.json()
  } catch (error) {
    if (error.status) throw error
    const netErr = new Error('Нет связи с сервером (Network Error: проверьте запуск бэкенда на порту 5000)')
    netErr.isNetworkError = true
    throw netErr
  }
}

/**
 * Регистрация нового талона
 */
export async function createTicket(body) {
  if (USE_MOCK) {
    const res = await mockCreateTicket(body)
    if (!res.ok) {
      const err = new Error(res.error || 'Ошибка при создании записи')
      err.status = res.status
      throw err
    }
    return res.data
  }

  try {
    const headers = {
      ...getAuthHeaders(),
      'Content-Type': 'application/json'
    }

    const response = await fetch(`${baseUrl}/api/tickets`, {
      method: 'POST',
      headers,
      body: JSON.stringify(body)
    })

    if (!response.ok) {
      let errorMsg = `Ошибка сервера (${response.status})`
      try {
        const data = await response.json()
        if (data.title || data.detail) errorMsg = data.detail || data.title
      } catch (_) {}

      const err = new Error(errorMsg)
      err.status = response.status
      throw err
    }

    return await response.json()
  } catch (error) {
    if (error.status) throw error
    const netErr = new Error('Нет связи с сервером (Network Error)')
    netErr.isNetworkError = true
    throw netErr
  }
}

/**
 * Назначение оператора на талон (PATCH /api/tickets/{id}/assignee)
 */
export async function assignTicket(id, assigneeUserId) {
  const headers = {
    ...getAuthHeaders(),
    'Content-Type': 'application/json'
  }

  const response = await fetch(`${baseUrl}/api/tickets/${id}/assignee`, {
    method: 'PATCH',
    headers,
    body: JSON.stringify({ assigneeUserId })
  })

  if (!response.ok) {
    let errorMsg = `Ошибка назначения (${response.status})`
    try {
      const data = await response.json()
      if (data.detail || data.title) errorMsg = data.detail || data.title
    } catch (_) {}
    const err = new Error(errorMsg)
    err.status = response.status
    throw err
  }

  return await response.json()
}

/**
 * Изменение статуса талона (PATCH /api/tickets/{id}/status)
 */
export async function updateTicketStatus(id, status) {
  const headers = {
    ...getAuthHeaders(),
    'Content-Type': 'application/json'
  }

  const response = await fetch(`${baseUrl}/api/tickets/${id}/status`, {
    method: 'PATCH',
    headers,
    body: JSON.stringify({ status })
  })

  if (!response.ok) {
    let errorMsg = `Ошибка изменения статуса (${response.status})`
    try {
      const data = await response.json()
      if (data.detail || data.title) errorMsg = data.detail || data.title
    } catch (_) {}
    const err = new Error(errorMsg)
    err.status = response.status
    throw err
  }

  return await response.json()
}
