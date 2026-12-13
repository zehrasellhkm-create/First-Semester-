<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login, currentUser, roleLabels } from '../authStore.js'
import { describeError } from '../api/http.js'

const router = useRouter()

const form = ref({ login: '', password: '' })
const error = ref('')
const isSubmitting = ref(false)

async function onLogin() {
  if (isSubmitting.value) return
  error.value = ''
  if (!form.value.login.trim() || !form.value.password) {
    error.value = 'Введите логин и пароль'
    return
  }

  isSubmitting.value = true
  try {
    await login(form.value.login.trim(), form.value.password)
    router.push('/')
  } catch (err) {
    error.value = describeError(err)
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <main>
    <h1>Вход в систему</h1>

    <p v-if="currentUser">
      Вы вошли как {{ currentUser.fullName }} ({{ roleLabels[currentUser.role] }}).
    </p>

    <form @submit.prevent="onLogin">
      <label for="login">Логин</label>
      <input id="login" v-model="form.login" name="login" autocomplete="username" />

      <label for="password">Пароль</label>
      <input
        id="password"
        v-model="form.password"
        name="password"
        type="password"
        autocomplete="current-password"
      />

      <p v-if="error" class="error" role="alert">{{ error }}</p>

      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Входим…' : 'Войти' }}
      </button>
    </form>
  </main>
</template>

<style scoped>
form {
  display: flex;
  flex-direction: column;
  gap: 6px;
  max-width: 420px;
}

form button {
  margin-top: 12px;
  align-self: flex-start;
}

input {
  padding: 6px;
}

.error {
  color: #b00020;
  margin: 0;
}
</style>
