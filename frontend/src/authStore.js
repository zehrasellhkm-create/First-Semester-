import { ref } from 'vue'
import { login as apiLogin, logout as apiLogout, getMe } from './api/auth.js'

// Кто сейчас вошёл: { id, login, fullName, role } или null
export const currentUser = ref(null)

export const roleLabels = {
  Student: 'Студент',
  Head: 'Заведующий лабораторией',
  Engineer: 'Инженер лаборатории'
}

// При загрузке страницы узнаём, есть ли cookie входа
export async function loadCurrentUser() {
  try {
    currentUser.value = await getMe()
  } catch {
    currentUser.value = null
  }
}

export async function login(loginName, password) {
  currentUser.value = await apiLogin(loginName, password)
}

export async function logout() {
  try {
    await apiLogout()
  } finally {
    currentUser.value = null
  }
}
