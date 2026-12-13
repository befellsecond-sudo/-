import { inspectionTypes } from '../inspectionTypes.js'
import { createMockTicket, getMockTickets } from './mockTickets.js'
import { httpError, requestJson, useMock } from './request.js'

export async function getTickets() {
  return useMock ? (await getMockTickets()).data : requestJson('tickets')
}

export async function createTicket(body) {
  if (!useMock) return requestJson('tickets', 'POST', body)

  const response = await createMockTicket(body)
  if (!response.ok) throw httpError(response.status)
  return response.data
}

export const getInspectionTypes = () => useMock ? Promise.resolve(inspectionTypes) : requestJson('inspection-types')
export const getExperts = () => requestJson('experts')
export const assignExpert = (id, assigneeUserId) => requestJson('tickets/' + id + '/assignee', 'PATCH', { assigneeUserId })
export const startInspection = (id) => requestJson('tickets/' + id + '/status', 'PATCH', { status: 'InProgress' })
