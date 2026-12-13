<script setup>
import { onMounted, ref } from 'vue'

const inspectionTypes = [
  { id: 2, name: 'Осмотр легкового автомобиля' },
  { id: 3, name: 'Осмотр лёгкого грузового автомобиля' },
]

const titleField = ref(null)
const inspectionTypeId = ref('')

onMounted(() => titleField.value?.focus())
</script>

<template>
  <section aria-labelledby="new-heading">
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
</template>
