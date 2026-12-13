import { http, ApiError, describeError } from './http.js'
import { mockGetAll, mockCreate, mockAssign, mockChangeStatus } from './mockTickets.js'

export { ApiError, describeError }

// ЛР12: mock выключен. Переключатель — VITE_USE_MOCK в .env (true — учебный mock из ЛР6)
const USE_MOCK = import.meta.env.VITE_USE_MOCK === 'true'

const path = '/api/access-requests'

async function fromMock(promise) {
  const result = await promise
  if (!result.ok) throw new ApiError(result.status, result.data)
  return result.data
}

export function getTickets() {
  return USE_MOCK ? fromMock(mockGetAll()) : http('GET', path)
}

export function createTicket(body) {
  return USE_MOCK ? fromMock(mockCreate(body)) : http('POST', path, body)
}

// Два разных PATCH: назначение и смена статуса
export function assignTicket(id, assigneeUserId) {
  return USE_MOCK
    ? fromMock(mockAssign(id, assigneeUserId))
    : http('PATCH', `${path}/${id}/assignee`, { assigneeUserId })
}

export function changeTicketStatus(id, status) {
  return USE_MOCK
    ? fromMock(mockChangeStatus(id, status))
    : http('PATCH', `${path}/${id}/status`, { status })
}
