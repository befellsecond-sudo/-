import { ref } from 'vue'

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
