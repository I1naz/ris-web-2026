import { mockGetTickets, mockCreateTicket, mockAssignTicket, mockUpdateTicketStatus, force500, setForce500 } from './mockTickets'

const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
export const USE_MOCK = import.meta.env.VITE_USE_MOCK === 'true'

export { force500, setForce500 }

function getAuthHeaders() {
  const token = localStorage.getItem('mfc_token')
  const headers = { 'Accept': 'application/json' }
  if (token) headers['Authorization'] = `Bearer ${token}`
  return headers
}

export function getCurrentUser() {
  try {
    const raw = localStorage.getItem('mfc_user')
    return raw ? JSON.parse(raw) : null
  } catch (_) {
    return null
  }
}

/**
 * Получение списка талонов очереди
 */
export async function getTickets() {
  if (USE_MOCK) {
    const res = await mockGetTickets()
    if (!res.ok) {
      const err = new Error(res.error || 'Ошибка при получении данных')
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
    const netErr = new Error('Нет связи с сервером (Network Error)')
    netErr.isNetworkError = true
    throw netErr
  }
}

/**
 * Создание талона
 */
export async function createTicket(body) {
  if (USE_MOCK) {
    const res = await mockCreateTicket(body)
    if (!res.ok) {
      const err = new Error(res.error || 'Ошибка при создании')
      err.status = res.status
      throw err
    }
    return res.data
  }

  const response = await fetch(`${baseUrl}/api/tickets`, {
    method: 'POST',
    headers: { ...getAuthHeaders(), 'Content-Type': 'application/json' },
    body: JSON.stringify(body)
  })

  if (!response.ok) {
    let msg = `Ошибка сервера (${response.status})`
    try {
      const data = await response.json()
      if (data.detail || data.title) msg = data.detail || data.title
    } catch (_) {}
    const err = new Error(msg)
    err.status = response.status
    throw err
  }
  return await response.json()
}

/**
 * Назначение оператора окна (PATCH /api/tickets/{id}/assignee)
 */
export async function assignTicket(id, assigneeUserId) {
  if (USE_MOCK) {
    const res = await mockAssignTicket(id, assigneeUserId)
    if (!res.ok) {
      const err = new Error(res.error || 'Ошибка при назначении')
      err.status = res.status
      throw err
    }
    return res.data
  }

  const response = await fetch(`${baseUrl}/api/tickets/${id}/assignee`, {
    method: 'PATCH',
    headers: { ...getAuthHeaders(), 'Content-Type': 'application/json' },
    body: JSON.stringify({ assigneeUserId: assigneeUserId ? Number(assigneeUserId) : null })
  })

  if (!response.ok) {
    let msg = `Ошибка (${response.status})`
    try {
      const data = await response.json()
      if (data.detail || data.title) msg = data.detail || data.title
    } catch (_) {}
    const err = new Error(msg)
    err.status = response.status
    throw err
  }
  return await response.json()
}

/**
 * Изменение статуса: Вызов к окну, закрытие, отмена (PATCH /api/tickets/{id}/status)
 */
export async function updateTicketStatus(id, status) {
  const user = getCurrentUser()
  if (USE_MOCK) {
    const res = await mockUpdateTicketStatus(id, status, user ? user.id : null, user ? user.role : null)
    if (!res.ok) {
      const err = new Error(res.error || 'Ошибка смены статуса')
      err.status = res.status
      throw err
    }
    return res.data
  }

  const response = await fetch(`${baseUrl}/api/tickets/${id}/status`, {
    method: 'PATCH',
    headers: { ...getAuthHeaders(), 'Content-Type': 'application/json' },
    body: JSON.stringify({ status })
  })

  if (!response.ok) {
    let msg = `Ошибка (${response.status})`
    try {
      const data = await response.json()
      if (data.detail || data.title) msg = data.detail || data.title
    } catch (_) {}
    const err = new Error(msg)
    err.status = response.status
    throw err
  }
  return await response.json()
}
