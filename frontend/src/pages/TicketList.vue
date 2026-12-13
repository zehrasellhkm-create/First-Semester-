<script setup>
import { ref, onMounted } from 'vue'
import TicketTable from '../components/TicketTable.vue'
import { items, loadItems } from '../ticketsStore.js'
import { assignTicket, changeTicketStatus, describeError, ApiError } from '../api/tickets.js'
import { getLaboratories, getEngineers } from '../api/lookup.js'
import { currentUser } from '../authStore.js'

// Одно состояние: 'loading' | 'empty' | 'data' | 'error'
const screen = ref('loading')
const errorText = ref('')
const needLogin = ref(false)

const laboratories = ref([])
const engineers = ref([])

const actionError = ref('')
const busyId = ref(null)

async function load() {
  screen.value = 'loading'
  errorText.value = ''
  needLogin.value = false
  try {
    await loadItems()
    screen.value = items.value.length === 0 ? 'empty' : 'data'
  } catch (err) {
    needLogin.value = err instanceof ApiError && err.status === 401
    errorText.value = describeError(err)
    screen.value = 'error'
  }
}

// Справочники для названий и выпадающего списка (не обязательны для показа списка)
async function loadLookups() {
  if (!currentUser.value) return
  try {
    laboratories.value = await getLaboratories()
    if (currentUser.value.role === 'Head') engineers.value = await getEngineers()
  } catch {
    // без справочников покажем просто id
  }
}

async function runAction(id, action) {
  if (busyId.value) return
  actionError.value = ''
  busyId.value = id
  try {
    await action()
    await loadItems()
    screen.value = items.value.length === 0 ? 'empty' : 'data'
  } catch (err) {
    actionError.value = describeError(err)
  } finally {
    busyId.value = null
  }
}

function onAssign(id, userId) {
  runAction(id, () => assignTicket(id, userId))
}

function onStatus(id, status) {
  runAction(id, () => changeTicketStatus(id, status))
}

onMounted(() => {
  load()
  loadLookups()
})
</script>

<template>
  <main>
    <h1>Заявки на допуск в лабораторию</h1>

    <p v-if="screen === 'loading'">Загрузка…</p>
    <p v-else-if="screen === 'empty'">Записей пока нет</p>
    <div v-else-if="screen === 'error'">
      <p class="error" role="alert">{{ errorText }}</p>
      <router-link v-if="needLogin" to="/login">Перейти ко входу</router-link>
      <button v-else type="button" @click="load">Повторить</button>
    </div>
    <template v-else>
      <p v-if="actionError" class="error" role="alert">{{ actionError }}</p>
      <TicketTable
        :items="items"
        :current-user="currentUser"
        :laboratories="laboratories"
        :engineers="engineers"
        :busy-id="busyId"
        @assign="onAssign"
        @status="onStatus"
      />
    </template>
  </main>
</template>

<style scoped>
.error {
  color: #b00020;
}
</style>
