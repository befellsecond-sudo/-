<script setup>
import { useMock } from '../api/request.js'
import { currentUser } from '../session.js'
</script>

<template>
  <header class="site-header">
    <div class="page-width header-layout">
      <div class="site-name">Электронная запись <span>АО «Таттехконтроль»</span></div>

      <nav class="screen-navigation" aria-label="Экраны приложения">
        <RouterLink v-if="useMock || currentUser" to="/">Заявки</RouterLink>
        <RouterLink v-if="useMock || currentUser?.role === 'Receiver'" to="/new">Создать заявку</RouterLink>
        <RouterLink to="/login">{{ currentUser?.login ?? 'Вход' }}</RouterLink>
      </nav>
    </div>
  </header>
</template>
