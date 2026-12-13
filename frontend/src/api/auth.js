async function authRequest(path, options) {
  let response
  try {
    response = await fetch('/api/auth/' + path, options)
  } catch {
    throw new Error('Нет связи с сервером.')
  }

  if (response.status === 401 || response.status === 204) return null
  if (!response.ok) throw new Error('Не удалось выполнить запрос входа.')
  return response.json()
}

export const getSession = () => authRequest('me')

export const login = (credentials) => authRequest('login', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify(credentials),
})

export const logout = () => authRequest('logout', { method: 'POST' })
