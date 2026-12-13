import { createRouter, createWebHistory } from 'vue-router'
import Login from './pages/Login.vue'
import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'

export default createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', component: TicketList },
    { path: '/new', component: TicketNew },
    { path: '/login', component: Login },
  ],
})
