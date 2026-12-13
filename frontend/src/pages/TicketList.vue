<script setup>
import { onMounted, onUnmounted, ref } from 'vue'
import { getTickets } from '../api/tickets.js'
import TicketTable from '../components/TicketTable.vue'
import { items } from '../ticketsStore.js'

const screen = ref('loading')
const listError = ref('')
let active = true

onMounted(async () => {
  try {
    const tickets = await getTickets()
    if (!active) return
    items.value = tickets
    screen.value = tickets.length === 0 ? 'empty' : 'data'
  } catch (error) {
    if (!active) return
    listError.value = error.message
    screen.value = 'error'
  }
})

onUnmounted(() => {
  active = false
})
</script>

<template>
  <section aria-labelledby="list-heading">
    <div class="page-heading">
      <div>
        <h1 id="list-heading">Заявки на техосмотр</h1>
      </div>
      <RouterLink class="primary-button" to="/new">
        Создать заявку
      </RouterLink>
    </div>

    <p v-if="screen === 'loading'" class="list-message" role="status">Загрузка…</p>
    <p v-else-if="screen === 'empty'" class="list-message" role="status">Записей пока нет.</p>
    <p v-else-if="screen === 'error'" class="list-message list-message--error" role="alert">
      {{ listError }}
    </p>
    <TicketTable v-else :items="items" />
  </section>
</template>
