import { requestJson } from './request.js'

export async function getSession() {
  try {
    return await requestJson('auth/me')
  } catch (error) {
    if (error.status === 401) return null
    throw error
  }
}

export const login = (credentials) => requestJson('auth/login', 'POST', credentials)

export async function logout() {
  try {
    await requestJson('auth/logout', 'POST')
  } catch (error) {
    if (error.status !== 401) throw error
  }
}
