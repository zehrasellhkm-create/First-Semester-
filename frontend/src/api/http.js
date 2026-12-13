// Общий fetch к API: адрес из .env, cookie входа отправляется всегда (credentials: 'include')
const baseUrl = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5000'

// Ошибка, когда сервер ответил, но с кодом не 2xx (400, 401, 403, 404, 409, 500)
export class ApiError extends Error {
  constructor(status, data) {
    super(`HTTP ${status}`)
    this.status = status
    this.data = data
  }
}

export async function http(method, path, body) {
  const options = { method, credentials: 'include' }
  if (body !== undefined) {
    options.headers = { 'Content-Type': 'application/json' }
    options.body = JSON.stringify(body)
  }

  // Если ответа нет (сервер не запущен, CORS, сеть), fetch выбросит ошибку сам
  const response = await fetch(baseUrl + path, options)
  const data = response.status === 204 ? null : await response.json().catch(() => null)

  // 4xx и 5xx не попадают в catch: проверяем response.ok
  if (!response.ok) throw new ApiError(response.status, data)
  return data
}

// Разные тексты для разных отказов
export function describeError(err) {
  if (err instanceof ApiError) {
    const detail = err.data?.detail
    if (err.status === 400) {
      const fields = err.data?.errors ? Object.values(err.data.errors).flat().join('; ') : detail
      return fields ? `Проверьте поля: ${fields}` : 'Проверьте поля'
    }
    if (err.status === 401) return err.data?.title === 'Неверный логин или пароль'
      ? 'Неверный логин или пароль'
      : 'Нужно войти в систему'
    if (err.status === 403) return detail ? `Нет доступа: ${detail}` : 'Нет доступа для вашей роли'
    if (err.status === 404) return detail ?? 'Запись не найдена'
    if (err.status === 409) return detail ?? 'Действие противоречит правилам процесса'
    if (err.status >= 500) return 'Сервер не смог обработать запрос'
    return `Запрос отклонён (код ${err.status})`
  }
  return 'Нет связи с сервером'
}
