<script setup>
import { onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { login, logout } from '../api/auth.js'
import { useMock } from '../api/request.js'
import { currentUser, ensureSession, setSession } from '../session.js'

const route = useRoute()
const router = useRouter()

const loginName = ref('')
const password = ref('')
const busy = ref(true)
const errorMessage = ref(route.query.expired === '1' ? 'Сессия истекла. Войдите снова.' : '')

const roleLabels = {
  Receiver: 'Принимающий',
  Expert: 'Технический эксперт',
}

onMounted(async () => {
  try {
    await ensureSession()
  } catch (error) {
    errorMessage.value = error.message
  } finally {
    busy.value = false
  }
})

async function submitLogin() {
  if (busy.value) return
  busy.value = true
  errorMessage.value = ''
  try {
    const user = await login({ login: loginName.value, password: password.value })
    setSession(user)
    if (!useMock) {
      await router.replace(user.role === 'Receiver' && route.query.next === 'new' ? '/new' : '/')
    }
  } catch (error) {
    errorMessage.value = error.status === 401 ? 'Неверный логин или пароль.' : error.message
  } finally {
    password.value = ''
    busy.value = false
  }
}

async function submitLogout() {
  if (busy.value) return
  busy.value = true
  errorMessage.value = ''
  try {
    await logout()
    setSession(null)
  } catch (error) {
    errorMessage.value = error.message
  } finally {
    busy.value = false
  }
}
</script>

<template>
  <section aria-labelledby="login-heading">
    <div class="page-heading">
      <h1 id="login-heading">Вход</h1>
    </div>

    <p v-if="errorMessage" class="field-error" role="alert">{{ errorMessage }}</p>

    <div v-if="currentUser" class="form-panel form-panel--login">
      <p role="status">Вы вошли как <strong>{{ currentUser.login }}</strong>. {{ roleLabels[currentUser.role] }}.</p>
      <button class="primary-button" type="button" :disabled="busy" @click="submitLogout">
        Выйти
      </button>
    </div>

    <form v-else class="form-panel form-panel--login" aria-labelledby="login-heading" @submit.prevent="submitLogin">
      <div class="field">
        <label for="login">Логин</label>
        <input
          id="login"
          v-model.trim="loginName"
          name="login"
          type="text"
          autocomplete="username"
          maxlength="128"
          required
        />
      </div>

      <div class="field">
        <label for="password">Пароль</label>
        <input
          id="password"
          v-model="password"
          name="password"
          type="password"
          autocomplete="current-password"
          maxlength="256"
          required
        />
      </div>

      <button class="primary-button" type="submit" :disabled="busy">Войти</button>
    </form>
  </section>
</template>
