<script setup>
import { onMounted, ref } from 'vue'
import { getSession, login, logout } from '../api/auth.js'

const loginName = ref('')
const password = ref('')
const session = ref(null)
const busy = ref(true)
const errorMessage = ref('')

const roleLabels = {
  Receiver: 'Принимающий',
  Expert: 'Технический эксперт',
}

onMounted(async () => {
  try {
    session.value = await getSession()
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
    session.value = await login({ login: loginName.value, password: password.value })
    if (!session.value) errorMessage.value = 'Неверный логин или пароль.'
  } catch (error) {
    errorMessage.value = error.message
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
    session.value = null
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

    <div v-if="session" class="form-panel form-panel--login">
      <p role="status">Вы вошли как <strong>{{ session.login }}</strong>. {{ roleLabels[session.role] }}.</p>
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
