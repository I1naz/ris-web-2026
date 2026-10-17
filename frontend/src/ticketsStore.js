import { ref } from 'vue'

// Учебный автоинкрементный счетчик id для ЛР5
const nextId = ref(4)

// Исходный список тестовых записей (в памяти браузера)
export const items = ref([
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
])

// Функция добавления талона в общий массив памяти (требование ЛР5, шаг E)
export function addItem({ title, siteId, description }) {
  const id = nextId.value++
  const number = `TKT-2026-${String(id).padStart(4, '0')}`

  const newTicket = {
    id,
    number,
    title,
    siteId, // гарантированно number
    description,
    status: 'New' // всегда статус New
  }

  items.value.unshift(newTicket)
  return newTicket
}
