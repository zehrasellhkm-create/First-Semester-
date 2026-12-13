import { http } from './http.js'

// Вход через cookie (ЛР11): сервер ставит cookie, браузер присылает её сам
export function login(loginName, password) {
  return http('POST', '/api/auth/login', { login: loginName, password })
}

export function logout() {
  return http('POST', '/api/auth/logout')
}

export function getMe() {
  return http('GET', '/api/auth/me')
}
