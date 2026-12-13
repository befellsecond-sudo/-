<script setup>
import { computed, onMounted, onUnmounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { useMock } from '../api/request.js'
import { assignExpert, getExperts, getTickets, startInspection } from '../api/tickets.js'
import TicketTable from '../components/TicketTable.vue'
import { currentUser, redirectOnExpiredSession } from '../session.js'
import { items } from '../ticketsStore.js'

const router = useRouter()
const screen = ref('loading')
const listError = ref('')
const actionError = ref('')
const experts = ref([])
const selectedExperts = ref({})
const pendingId = ref(null)
const canAssign = computed(() => !useMock && currentUser.value?.role === 'Receiver')
const canStart = computed(() => !useMock && currentUser.value?.role === 'Expert')
let active = true

async function loadTickets() {
  try {
    const tickets = await getTickets()
    if (!active) return
    items.value = tickets
    screen.value = tickets.length === 0 ? 'empty' : 'data'
  } catch (error) {
    if (!active || redirectOnExpiredSession(error, router)) return
    listError.value = error.message
    screen.value = 'error'
  }
}

async function loadExperts() {
  try {
    const available = await getExperts()
    if (active) experts.value = available
  } catch (error) {
    if (active && !redirectOnExpiredSession(error, router)) {
      actionError.value = 'Не удалось загрузить список экспертов. ' + error.message
    }
  }
}

onMounted(() => {
  loadTickets()
  if (canAssign.value) loadExperts()
})

onUnmounted(() => { active = false })

async function updateTicket(id, request) {
  if (pendingId.value !== null) return
  pendingId.value = id
  actionError.value = ''
  try {
    const updated = await request()
    if (active) items.value = items.value.map(item => item.id === updated.id ? updated : item)
  } catch (error) {
    if (active && !redirectOnExpiredSession(error, router)) actionError.value = error.message
  } finally {
    pendingId.value = null
  }
}
</script>

<template>
  <section aria-labelledby="list-heading">
    <div class="page-heading">
      <h1 id="list-heading">Заявки на техосмотр</h1>
      <RouterLink v-if="useMock || canAssign" class="primary-button" to="/new">
        Создать заявку
      </RouterLink>
    </div>

    <p v-if="actionError" class="field-error submit-error" role="alert">{{ actionError }}</p>
    <p v-if="screen === 'loading'" class="list-message" role="status">Загрузка…</p>
    <p v-else-if="screen === 'empty'" class="list-message" role="status">Записей пока нет.</p>
    <p v-else-if="screen === 'error'" class="list-message list-message--error" role="alert">
      {{ listError }}
    </p>
    <TicketTable v-else :items="items">
      <template v-if="canAssign || canStart" #actions="{ item }">
        <div v-if="canAssign && item.status === 'New' && item.assigneeUserId === null" class="ticket-action">
          <select
            v-model.number="selectedExperts[item.id]"
            :aria-label="'Эксперт для ' + item.number"
            :disabled="pendingId !== null || experts.length === 0"
          >
            <option disabled :value="undefined">Выберите эксперта</option>
            <option v-for="expert in experts" :key="expert.id" :value="expert.id">{{ expert.login }}</option>
          </select>
          <button
            class="primary-button"
            type="button"
            :disabled="pendingId !== null || !Number.isInteger(selectedExperts[item.id])"
            @click="updateTicket(item.id, () => assignExpert(item.id, selectedExperts[item.id]))"
          >
            Назначить
          </button>
        </div>
        <button
          v-else-if="canStart && item.status === 'New' && item.assigneeUserId === currentUser.id"
          class="primary-button"
          type="button"
          :disabled="pendingId !== null"
          @click="updateTicket(item.id, () => startInspection(item.id))"
        >
          Начать осмотр
        </button>
        <span v-else>—</span>
      </template>
    </TicketTable>
  </section>
</template>
