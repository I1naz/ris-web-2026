// Имитация серверного хранилища для Mock API (ЛР6)
let mockDb = [
  {
    id: 1,
    number: 'A-101',
    title: 'Галимов Р. М. / Замена паспорта РФ',
    siteId: 3,
    status: 'New',
    description: 'Достижение возраста 45 лет, комплект документов проверен.'
  },
  {
    id: 2,
    number: 'B-204',
    title: 'Николаева Е. С. / Регистрация прав ЕГРН',
    siteId: 1,
    status: 'InProgress',
    description: 'Договор купли-продажи квартиры, пакет на 3 объекта.'
  },
  {
    id: 3,
    number: 'C-012',
    title: 'Васильев А. В. / Справка о несудимости',
    siteId: 5,
    status: 'Closed',
    description: 'Готовый документ выдан заявителю лично под роспись.'
  }
]

let nextMockId = 4

// Учебный флаг для воспроизведения ошибки 500 (Шаг G методички)
export let force500 = false
export function setForce500(value) {
  force500 = Boolean(value)
}

// Задержка ответа 500 мс (для отображения индикаторов загрузки)
const delay = (ms = 500) => new Promise((resolve) => setTimeout(resolve, ms))

/**
 * Mock GET /api/tickets
 */
export async function mockGetTickets() {
  await delay(500)

  if (force500) {
    return {
      ok: false,
      status: 500,
      error: 'Внутренняя ошибка сервера (эмуляция 500: база данных недоступна)'
    }
  }

  return {
    ok: true,
    status: 200,
    data: [...mockDb]
  }
}

/**
 * Mock POST /api/tickets
 */
export async function mockCreateTicket(body) {
  await delay(500)

  if (force500) {
    return {
      ok: false,
      status: 500,
      error: 'Внутренняя ошибка сервера (эмуляция 500)'
    }
  }

  // Серверная валидация: короткий title -> 400 Bad Request
  if (!body.title || body.title.trim().length < 5) {
    return {
      ok: false,
      status: 400,
      error: 'Ошибка валидации: Длина заголовка должна составлять от 5 до 80 символов.'
    }
  }

  if (!body.siteId || body.siteId <= 0) {
    return {
      ok: false,
      status: 400,
      error: 'Ошибка валидации: Указан некорректный идентификатор услуги siteId.'
    }
  }

  const id = nextMockId++
  // Генерация серверного номера и присвоение статуса New сервером
  const newTicket = {
    id,
    number: `TKT-2026-${String(id).padStart(4, '0')}`,
    title: body.title.trim(),
    siteId: body.siteId,
    description: body.description ? body.description.trim() : '',
    status: 'New'
  }

  mockDb.unshift(newTicket)

  return {
    ok: true,
    status: 201,
    data: newTicket
  }
}
