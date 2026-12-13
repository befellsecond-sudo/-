import { ref } from 'vue'

export const inspectionTypes = [
  { id: 2, name: 'Осмотр легкового автомобиля' },
  { id: 3, name: 'Осмотр лёгкого грузового автомобиля' },
]

export const items = ref([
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
])

let nextId = Math.max(0, ...items.value.map((item) => item.id)) + 1

export function addItem({ title, inspectionTypeId, description }) {
  const id = nextId++
  const inspectionType = inspectionTypes.find((type) => type.id === inspectionTypeId)

  items.value.push({
    id,
    number: `TMP-${id}`,
    title,
    inspectionTypeId,
    inspectionTypeName: inspectionType.name,
    description,
    status: 'New',
    assigneeLogin: null,
  })
}
