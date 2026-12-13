<script setup>
import { onMounted, onUnmounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { createTicket } from '../api/tickets.js'
import { inspectionTypes } from '../inspectionTypes.js'
import { items } from '../ticketsStore.js'

const router = useRouter()
const titleField = ref(null)
const emptyForm = () => ({ title: '', inspectionTypeId: '', description: '' })

const form = ref(emptyForm())
const errors = ref({})
const submitError = ref('')
const isSubmitting = ref(false)
let active = true

onMounted(() => titleField.value?.focus())

onUnmounted(() => {
  active = false
})

async function onCreate() {
  if (isSubmitting.value) return

  submitError.value = ''

  const { inspectionTypeId, description } = form.value
  const title = form.value.title.trim()
  const fieldErrors = {}

  if (title.length < 5 || title.length > 80) {
    fieldErrors.title = 'Введите заголовок длиной от 5 до 80 символов.'
  }

  if (
    !Number.isInteger(inspectionTypeId) ||
    inspectionTypeId <= 0 ||
    !inspectionTypes.some((type) => type.id === inspectionTypeId)
  ) {
    fieldErrors.inspectionTypeId = 'Выберите вид осмотра из списка.'
  }

  if (description.length < 10 || description.length > 500) {
    fieldErrors.description = 'Введите описание длиной от 10 до 500 символов.'
  }

  errors.value = fieldErrors
  if (Object.keys(fieldErrors).length > 0) return

  isSubmitting.value = true
  try {
    const ticket = await createTicket({ title, inspectionTypeId, description })
    items.value = [...items.value.filter((item) => item.id !== ticket.id), ticket]
    form.value = emptyForm()
    if (active) await router.push('/')
  } catch (error) {
    submitError.value = error.message
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <section aria-labelledby="new-heading">
    <div class="page-heading">
      <div>
        <h1 id="new-heading">Новая заявка</h1>
      </div>
    </div>

    <form class="form-panel" aria-labelledby="new-heading" novalidate @submit.prevent="onCreate">
      <div class="field">
        <label for="title">Заголовок</label>
        <input
          id="title"
          ref="titleField"
          v-model="form.title"
          name="title"
          type="text"
          required
          minlength="5"
          maxlength="80"
          :aria-invalid="Boolean(errors.title)"
          :aria-describedby="errors.title ? 'title-hint title-error' : 'title-hint'"
        />
        <small id="title-hint">От 5 до 80 символов</small>
        <p v-if="errors.title" id="title-error" class="field-error" role="alert">
          {{ errors.title }}
        </p>
      </div>

      <div class="field">
        <label for="inspectionTypeId">Вид осмотра</label>
        <select
          id="inspectionTypeId"
          v-model.number="form.inspectionTypeId"
          name="inspectionTypeId"
          required
          :aria-invalid="Boolean(errors.inspectionTypeId)"
          :aria-describedby="errors.inspectionTypeId ? 'inspection-type-error' : undefined"
        >
          <option disabled value="">Выберите вид осмотра</option>
          <option v-for="type in inspectionTypes" :key="type.id" :value="type.id">
            {{ type.name }}
          </option>
        </select>
        <p v-if="errors.inspectionTypeId" id="inspection-type-error" class="field-error" role="alert">
          {{ errors.inspectionTypeId }}
        </p>
      </div>

      <div class="field">
        <label for="description">Описание</label>
        <textarea
          id="description"
          v-model="form.description"
          name="description"
          rows="4"
          required
          minlength="10"
          maxlength="500"
          :aria-invalid="Boolean(errors.description)"
          :aria-describedby="errors.description ? 'description-hint description-error' : 'description-hint'"
        ></textarea>
        <small id="description-hint">От 10 до 500 символов</small>
        <p v-if="errors.description" id="description-error" class="field-error" role="alert">
          {{ errors.description }}
        </p>
      </div>

      <p v-if="submitError" class="field-error submit-error" role="alert">
        {{ submitError }}
      </p>

      <button class="primary-button" type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Создаём…' : 'Создать' }}
      </button>
    </form>
  </section>
</template>
