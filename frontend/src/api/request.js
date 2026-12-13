export const useMock = import.meta.env.VITE_USE_MOCK === 'true'
const baseUrl = (import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000').replace(/\/+$/, '')

const errorMessages = {
  400: 'Проверьте поля заявки.',
  401: 'Войдите, чтобы продолжить.',
  403: 'У вас нет прав на это действие.',
  404: 'Запись не найдена.',
  409: 'Действие недоступно для текущего состояния заявки. Обновите список.',
}

export function httpError(status) {
  const message = errorMessages[status] ??
    (status >= 500 ? 'Сервер не смог обработать запрос.' : 'Запрос завершился ошибкой (' + status + ').')
  return Object.assign(new Error(message), { status })
}

export async function requestJson(path, method = 'GET', body) {
  const options = { method, credentials: 'include' }
  if (body !== undefined) {
    options.headers = { 'Content-Type': 'application/json' }
    options.body = JSON.stringify(body)
  }

  let response
  try {
    response = await fetch(baseUrl + '/api/' + path, options)
  } catch {
    throw new Error('Нет связи с сервером.')
  }

  if (!response.ok) throw httpError(response.status)
  if (response.status === 204) return null

  try {
    return await response.json()
  } catch {
    throw new Error('Сервер вернул некорректный ответ.')
  }
}
