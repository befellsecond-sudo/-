<script setup>
import { nextTick, ref } from 'vue'

const screens = [
  { id: 'list', label: 'Заявки' },
  { id: 'new', label: 'Создать заявку' },
  { id: 'login', label: 'Вход' },
]

const inspectionTypes = [
  { id: 2, name: 'Осмотр легкового автомобиля' },
  { id: 3, name: 'Осмотр лёгкого грузового автомобиля' },
]

const items = [
  {
    id: 17,
    number: 'TO-000017',
    title: 'Первичный осмотр легкового автомобиля',
    inspectionTypeId: 2,
    inspectionTypeName: 'Осмотр легкового автомобиля',
    status: 'New',
    assigneeLogin: null,
  },
  {
    id: 18,
    number: 'TO-000018',
    title: 'Плановый осмотр грузового автомобиля',
    inspectionTypeId: 3,
    inspectionTypeName: 'Осмотр лёгкого грузового автомобиля',
    status: 'InProgress',
    assigneeLogin: 'expert.demo',
  },
]

const statusLabels = {
  New: 'Новая',
  InProgress: 'Осмотр выполняется',
  Closed: 'Заявка выполнена',
  Cancelled: 'Заявка отменена',
}

const screen = ref('list')
const titleField = ref(null)
const inspectionTypeId = ref('')

async function showScreen(nextScreen) {
  if (nextScreen === screen.value) return

  screen.value = nextScreen

  if (nextScreen === 'new') {
    inspectionTypeId.value = ''
    await nextTick()
    titleField.value?.focus()
  }
}
</script>

<template>
  <header class="site-header">
    <div class="page-width header-layout">
      <div class="site-name">Электронная запись <span>АО «Таттехконтроль»</span></div>

      <nav class="screen-navigation" aria-label="Экраны приложения">
        <button
          v-for="destination in screens"
          :key="destination.id"
          type="button"
          :aria-pressed="screen === destination.id"
          @click="showScreen(destination.id)"
        >
          {{ destination.label }}
        </button>
      </nav>
    </div>
  </header>

  <main class="page-width">
    <section v-if="screen === 'list'" aria-labelledby="list-heading">
      <div class="page-heading">
        <div>
          <h1 id="list-heading">Заявки на техосмотр</h1>
          <p>Учебный список заявок</p>
        </div>
        <button type="button" class="primary-button" @click="showScreen('new')">
          Создать заявку
        </button>
      </div>

      <div class="table-panel" role="region" aria-label="Таблица заявок" tabindex="0">
        <table aria-labelledby="list-heading">
          <thead>
            <tr>
              <th scope="col">Номер</th>
              <th scope="col">Заголовок</th>
              <th scope="col">Вид осмотра</th>
              <th scope="col">Эксперт</th>
              <th scope="col">Статус</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="item in items" :key="item.id">
              <th scope="row" class="ticket-number">{{ item.number }}</th>
              <td>{{ item.title }}</td>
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
            </tr>
          </tbody>
        </table>
      </div>
    </section>

    <section v-else-if="screen === 'new'" aria-labelledby="new-heading">
      <div class="page-heading">
        <div>
          <h1 id="new-heading">Новая заявка</h1>
          <p>Учебная форма. Данные пока не сохраняются.</p>
        </div>
      </div>

      <form class="form-panel" aria-labelledby="new-heading" @submit.prevent>
        <div class="field">
          <label for="title">Заголовок</label>
          <input
            id="title"
            ref="titleField"
            name="title"
            type="text"
            required
            minlength="5"
            maxlength="80"
            aria-describedby="title-hint"
          />
          <small id="title-hint">От 5 до 80 символов</small>
        </div>

        <div class="field">
          <label for="inspectionTypeId">Вид осмотра</label>
          <select id="inspectionTypeId" v-model="inspectionTypeId" name="inspectionTypeId" required>
            <option disabled value="">Выберите вид осмотра</option>
            <option v-for="type in inspectionTypes" :key="type.id" :value="type.id">
              {{ type.name }}
            </option>
          </select>
        </div>

        <div class="field">
          <label for="description">Описание</label>
          <textarea
            id="description"
            name="description"
            rows="4"
            required
            minlength="10"
            maxlength="500"
            aria-describedby="description-hint"
          ></textarea>
          <small id="description-hint">От 10 до 500 символов</small>
        </div>

        <button class="primary-button" type="submit">Создать</button>
      </form>
    </section>

    <section v-else-if="screen === 'login'" aria-labelledby="login-heading">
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
  </main>
</template>
