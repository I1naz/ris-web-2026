import { mockGetTickets, mockCreateTicket, force500, setForce500 } from './mockTickets'

// Адрес API берется строго из переменной окружения Vite (Шаг A)
const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

// Флаг переключения источников: true — mock, false — реальный fetch к ASP.NET Core
export const USE_MOCK = true

// Экспорт управления флагом ошибки 500 для тестов
export { force500, setForce500 }

/**
 * Получение списка талонов
 * @returns {Promise<Array>}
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

  // Реальная ветка fetch
  try {
    const response = await fetch(`${baseUrl}/api/tickets`, {
      method: 'GET',
      headers: { 'Accept': 'application/json' }
    })

    if (!response.ok) {
      const err = new Error(`Сервер ответил ошибкой: ${response.status}`)
      err.status = response.status
      throw err
    }

    return await response.json()
  } catch (error) {
    // Сетевая ошибка (сервер не запущен / нет связи) не подменяется кодом 500
    if (error.status) throw error
    const netErr = new Error('Нет связи с сервером (Network Error: проверьте запуск бэкенда на порту 5000)')
    netErr.isNetworkError = true
    throw netErr
  }
}

/**
 * Регистрация нового талона
 * @param {Object} body { title, siteId, description }
 * @returns {Promise<Object>}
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

  // Реальная ветка fetch
  try {
    const response = await fetch(`${baseUrl}/api/tickets`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'Accept': 'application/json'
      },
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
    const netErr = new Error('Нет связи с сервером (Network Error: проверьте соединение)')
    netErr.isNetworkError = true
    throw netErr
  }
}
