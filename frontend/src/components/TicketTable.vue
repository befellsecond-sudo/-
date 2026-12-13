<script setup>
defineProps({
  items: { type: Array, required: true },
})

const statusLabels = {
  New: 'Новая',
  InProgress: 'Осмотр выполняется',
  Closed: 'Заявка выполнена',
  Cancelled: 'Заявка отменена',
}
</script>

<template>
  <div class="table-panel" role="region" aria-label="Таблица заявок" tabindex="0">
    <table aria-labelledby="list-heading">
      <thead>
        <tr>
          <th scope="col">Номер</th>
          <th scope="col">Заголовок</th>
          <th scope="col">Описание</th>
          <th scope="col">Вид осмотра</th>
          <th scope="col">Эксперт</th>
          <th scope="col">Статус</th>
          <th v-if="$slots.actions" scope="col">Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <th scope="row" class="ticket-number">
            {{ item.number }}
            <span class="inspection-code">ID {{ item.id }}</span>
          </th>
          <td>{{ item.title }}</td>
          <td>{{ item.description }}</td>
          <td>
            {{ item.inspectionTypeName }}
            <span class="inspection-code">Код вида {{ item.inspectionTypeId }}</span>
          </td>
          <td>{{ item.assigneeLogin ?? 'Не назначен' }}</td>
          <td>
            <span class="status" :class="'status--' + item.status">
              {{ statusLabels[item.status] }}
            </span>
          </td>
          <td v-if="$slots.actions"><slot name="actions" :item="item" /></td>
        </tr>
      </tbody>
    </table>
  </div>
</template>
