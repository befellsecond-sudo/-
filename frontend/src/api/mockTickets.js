import { inspectionTypes } from '../inspectionTypes.js'

const scenario = import.meta.env.VITE_MOCK_SCENARIO
const force500 = scenario === 'force500'
const wait = () => new Promise((resolve) => setTimeout(resolve, 500))

function makeTicket(id, title, inspectionType, description, options = {}) {
  const {
    status = 'New',
    assigneeUserId = null,
    assigneeLogin = null,
    createdAt = new Date().toISOString(),
  } = options

  return {
    id,
    number: `TO-${String(id).padStart(6, '0')}`,
    title,
    inspectionTypeId: inspectionType.id,
    inspectionTypeName: inspectionType.name,
    description,
    status,
    createdByUserId: 3,
    assigneeUserId,
    assigneeLogin,
    createdAt,
  }
}

const tickets = scenario === 'empty'
  ? []
  : [
      makeTicket(
        17,
        'Первичный осмотр легкового автомобиля',
        inspectionTypes[0],
        'Заявка на первичный технический осмотр.',
        { createdAt: '2026-12-13T04:00:00Z' },
      ),
      makeTicket(
        18,
        'Плановый осмотр грузового автомобиля',
        inspectionTypes[1],
        'Заявка на плановый технический осмотр.',
        {
          status: 'InProgress',
          assigneeUserId: 5,
          assigneeLogin: 'expert.demo',
          createdAt: '2026-12-13T04:05:00Z',
        },
      ),
    ]

let nextId = 19

export async function getMockTickets() {
  await wait()
  return { ok: true, status: 200, data: tickets.map((ticket) => ({ ...ticket })) }
}

export async function createMockTicket(body) {
  await wait()
  const title = typeof body?.title === 'string' ? body.title.trim() : ''
  const description = typeof body?.description === 'string' ? body.description : ''
  const inspectionType = inspectionTypes.find((type) => type.id === body?.inspectionTypeId)

  if (
    title.length < 5 ||
    title.length > 80 ||
    description.length < 10 ||
    description.length > 500 ||
    !inspectionType
  ) {
    return { ok: false, status: 400, data: { title: 'Проверьте поля заявки.' } }
  }

  if (force500) {
    return { ok: false, status: 500, data: { title: 'Сервер не смог обработать запрос.' } }
  }

  const ticket = makeTicket(nextId++, title, inspectionType, description)
  tickets.push(ticket)
  return { ok: true, status: 201, data: { ...ticket } }
}
