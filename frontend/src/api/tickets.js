import { createMockTicket, getMockTickets } from './mockTickets.js'

const USE_MOCK = import.meta.env.VITE_USE_MOCK !== 'false'
const baseUrl = (import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000').replace(/\/+$/, '')

function httpError(status) {
  let message = `Запрос завершился ошибкой (${status}).`
  if (status === 400) message = 'Проверьте поля заявки.'
  if (status >= 500) message = 'Сервер не смог обработать запрос.'

  const error = new Error(message)
  error.status = status
  return error
}

async function requestTickets(method, body) {
  let response

  if (USE_MOCK) {
    response = method === 'POST' ? await createMockTicket(body) : await getMockTickets()
  } else {
    const options = { method }
    if (method === 'POST') {
      options.headers = { 'Content-Type': 'application/json' }
      options.body = JSON.stringify(body)
    }

    try {
      response = await fetch(`${baseUrl}/api/tickets`, options)
    } catch {
      throw new Error('Нет связи с сервером.')
    }
  }

  if (!response.ok) throw httpError(response.status)
  if (USE_MOCK) return response.data

  try {
    return await response.json()
  } catch {
    throw new Error('Сервер вернул некорректный ответ.')
  }
}

export function getTickets() {
  return requestTickets('GET')
}

export function createTicket(body) {
  return requestTickets('POST', body)
}
