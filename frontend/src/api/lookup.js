import { http } from './http.js'

// Справочники для выпадающих списков
export function getLaboratories() {
  return http('GET', '/api/laboratories')
}

export function getEngineers() {
  return http('GET', '/api/engineers')
}
