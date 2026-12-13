<script setup>
import TicketTable from '../components/TicketTable.vue'
import { items } from '../ticketsStore.js'
</script>

<template>
  <section aria-labelledby="list-heading">
    <div class="page-heading">
      <div>
        <h1 id="list-heading">Заявки на техосмотр</h1>
        <p>Учебный список заявок</p>
      </div>
      <RouterLink class="primary-button" to="/new">
        Создать заявку
      </RouterLink>
    </div>

    <TicketTable :items="items" />
  </section>
</template>
