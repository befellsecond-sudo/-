<template>
  <section aria-labelledby="login-heading">
    <div class="page-heading">
      <div>
        <h1 id="login-heading">Вход</h1>
        <p>Учебная форма. Учётные данные пока не проверяются.</p>
      </div>
    </div>

    <form class="form-panel form-panel--login" aria-labelledby="login-heading" @submit.prevent>
      <div class="field">
        <label for="login">Логин</label>
        <input id="login" name="login" type="text" autocomplete="username" required />
      </div>

      <div class="field">
        <label for="password">Пароль</label>
        <input
          id="password"
          name="password"
          type="password"
          autocomplete="current-password"
          required
        />
      </div>

      <button class="primary-button" type="submit">Войти</button>
    </form>
  </section>
</template>
