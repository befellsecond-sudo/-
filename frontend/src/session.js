import { shallowRef } from 'vue'
import { getSession } from './api/auth.js'
import { items } from './ticketsStore.js'

export const currentUser = shallowRef(null)
let sessionLoaded = false
let sessionRequest

export function setSession(user) {
  if (currentUser.value?.id !== user?.id) items.value = []
  currentUser.value = user
  sessionLoaded = true
}

export async function ensureSession() {
  if (sessionLoaded) return currentUser.value

  sessionRequest ??= getSession().then(user => {
    setSession(user)
    return user
  }).finally(() => { sessionRequest = undefined })

  return sessionRequest
}

export function redirectOnExpiredSession(error, router) {
  if (error.status !== 401) return false
  setSession(null)
  router.replace({ name: 'login', query: { expired: '1' } })
  return true
}
