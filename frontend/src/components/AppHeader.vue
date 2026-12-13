<script setup>
import { useRouter } from 'vue-router'
import { currentUser, logout, roleLabels } from '../authStore.js'

const router = useRouter()

async function onLogout() {
  await logout()
  router.push('/login')
}
</script>

<template>
  <header>
    <nav>
      <router-link to="/">Список</router-link>
      <router-link v-if="currentUser?.role === 'Student'" to="/new">Создать</router-link>
      <router-link v-if="!currentUser" to="/login">Вход</router-link>
    </nav>
    <div v-if="currentUser" class="user">
      <span>{{ currentUser.fullName }} ({{ roleLabels[currentUser.role] }})</span>
      <button type="button" @click="onLogout">Выйти</button>
    </div>
  </header>
</template>

<style scoped>
header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 16px;
  margin-bottom: 24px;
  flex-wrap: wrap;
}

nav {
  display: flex;
  gap: 16px;
}

.user {
  display: flex;
  align-items: center;
  gap: 8px;
}

.router-link-active {
  font-weight: bold;
}
</style>
