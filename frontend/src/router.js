import { createRouter, createWebHistory } from 'vue-router'
import { useMock } from './api/request.js'
import Login from './pages/Login.vue'
import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'
import { ensureSession } from './session.js'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'tickets', component: TicketList },
    { path: '/new', name: 'new-ticket', component: TicketNew },
    { path: '/login', name: 'login', component: Login },
  ],
})

router.beforeEach(async (to) => {
  if (useMock || to.name === 'login') return

  let user
  try {
    user = await ensureSession()
  } catch {
    return { name: 'login' }
  }

  if (!user) {
    return { name: 'login', query: to.name === 'new-ticket' ? { next: 'new' } : {} }
  }

  if (to.name === 'new-ticket' && user.role !== 'Receiver') return { name: 'tickets' }
})

export default router
