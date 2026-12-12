// Имитация серверного хранилища для Mock API (ЛР6, ЛР11, ЛР12)
let mockDb = [
  {
    id: 1,
    number: 'TKT-2026-0001',
    title: 'Галимов Р. М. / Замена паспорта РФ',
    siteId: 3,
    status: 'New',
    assigneeUserId: null,
    description: 'Достижение возраста 45 лет, комплект документов проверен.'
  },
  {
    id: 2,
    number: 'TKT-2026-0002',
    title: 'Николаева Е. С. / Регистрация прав ЕГРН',
    siteId: 1,
    status: 'InProgress',
    assigneeUserId: 2, // Окно 3 (Каримов)
    description: 'Договор купли-продажи квартиры, пакет на 3 объекта.'
  },
  {
    id: 3,
    number: 'TKT-2026-0003',
    title: 'Васильев А. В. / Справка о несудимости',
    siteId: 5,
    status: 'Closed',
    assigneeUserId: 3, // Окно 5 (Фахрутдинова)
    description: 'Готовый документ выдан заявителю лично под роспись.'
  }
]

let nextMockId = 4

// Учебный флаг для воспроизведения ошибки 500 (Шаг G методички)
export let force500 = false
export function setForce500(value) {
  force500 = Boolean(value)
}

// Задержка ответа 300 мс
const delay = (ms = 300) => new Promise((resolve) => setTimeout(resolve, ms))

/**
 * Mock GET /api/tickets
 */
export async function mockGetTickets() {
  await delay(300)

  if (force500) {
    return {
      ok: false,
      status: 500,
      error: 'Внутренняя ошибка сервера (эмуляция 500)'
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
  await delay(300)

  if (force500) {
    return {
      ok: false,
      status: 500,
      error: 'Внутренняя ошибка сервера (эмуляция 500)'
    }
  }

  if (!body.title || body.title.trim().length < 5) {
    return {
      ok: false,
      status: 400,
      error: 'Ошибка валидации: Длина темы должна быть от 5 до 80 символов.'
    }
  }

  if (!body.siteId || body.siteId <= 0) {
    return {
      ok: false,
      status: 400,
      error: 'Ошибка: выберите услугу.'
    }
  }

  const id = nextMockId++
  const newTicket = {
    id,
    number: `TKT-2026-${String(id).padStart(4, '0')}`,
    title: body.title.trim(),
    siteId: body.siteId,
    description: body.description ? body.description.trim() : '',
    status: 'New',
    assigneeUserId: null
  }

  mockDb.unshift(newTicket)

  return {
    ok: true,
    status: 201,
    data: newTicket
  }
}

/**
 * Mock PATCH /api/tickets/{id}/assignee (Назначение оператора окна)
 */
export async function mockAssignTicket(id, assigneeUserId) {
  await delay(300)
  const ticket = mockDb.find(t => t.id === Number(id))
  if (!ticket) {
    return { ok: false, status: 404, error: 'Талон не найден' }
  }

  ticket.assigneeUserId = assigneeUserId ? Number(assigneeUserId) : null
  return { ok: true, status: 200, data: ticket }
}

/**
 * Mock PATCH /api/tickets/{id}/status (Вызов к окну, работа, завершение)
 */
export async function mockUpdateTicketStatus(id, newStatus, currentUserId, currentUserRole) {
  await delay(300)
  const ticket = mockDb.find(t => t.id === Number(id))
  if (!ticket) {
    return { ok: false, status: 404, error: 'Талон не найден' }
  }

  // Проверка прав: оператор может менять статус только своего талона
  if (currentUserRole === 'Operator' && ticket.assigneeUserId && ticket.assigneeUserId !== Number(currentUserId)) {
    return {
      ok: false,
      status: 403,
      error: 'Доступ запрещен (403 Forbidden): оператор не может менять статус талона из другого окна!'
    }
  }

  // Нельзя перевести в InProgress без назначенного окна
  if (newStatus === 'InProgress' && !ticket.assigneeUserId) {
    return {
      ok: false,
      status: 409,
      error: 'Нельзя вызвать заявителя: сначала назначьте окно обслуживания!'
    }
  }

  ticket.status = newStatus
  return { ok: true, status: 200, data: ticket }
}
