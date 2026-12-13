<script setup>
import { ref } from 'vue'

const props = defineProps({
  items: { type: Array, required: true },
  currentUser: { type: Object, default: null },
  laboratories: { type: Array, default: () => [] },
  engineers: { type: Array, default: () => [] },
  busyId: { type: Number, default: null }
})

const emit = defineEmits(['assign', 'status'])

const statusLabels = {
  New: 'Новая',
  InProgress: 'В работе',
  Closed: 'Допуск выдан',
  Cancelled: 'Отменена'
}

// Какие переходы показывать инженеру (сервер всё равно проверит сам)
const nextStatuses = {
  New: [
    { status: 'InProgress', label: 'В работу' },
    { status: 'Cancelled', label: 'Отменить' }
  ],
  InProgress: [
    { status: 'Closed', label: 'Допуск выдан' },
    { status: 'Cancelled', label: 'Отменить' }
  ]
}

// Выбранный инженер в каждой строке (для заведующего)
const selectedEngineer = ref({})

function laboratoryName(id) {
  return props.laboratories.find((x) => x.id === id)?.name ?? `№ ${id}`
}

function assigneeName(id) {
  if (id == null) return '—'
  if (id === props.currentUser?.id) return `вы (${props.currentUser.fullName})`
  return props.engineers.find((x) => x.id === id)?.name ?? `пользователь ${id}`
}

function isOpen(item) {
  return item.status === 'New' || item.status === 'InProgress'
}

function onAssign(item) {
  const userId = selectedEngineer.value[item.id]
  if (userId) emit('assign', item.id, userId)
}
</script>

<template>
  <table>
    <thead>
      <tr>
        <th>id</th>
        <th>Номер</th>
        <th>Цель и описание</th>
        <th>Лаборатория</th>
        <th>Исполнитель</th>
        <th>Статус</th>
        <th v-if="currentUser?.role === 'Head' || currentUser?.role === 'Engineer'">Действие</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="item in items" :key="item.id">
        <td>{{ item.id }}</td>
        <td>{{ item.number }}</td>
        <td>
          <!-- Пользовательский текст выводим только через {{ }}: <script> покажется как текст (ЛР11, XSS) -->
          <strong>{{ item.title }}</strong>
          <div class="description">{{ item.description }}</div>
        </td>
        <td>{{ laboratoryName(item.laboratoryId) }}</td>
        <td>{{ assigneeName(item.assigneeUserId) }}</td>
        <td>{{ statusLabels[item.status] }} ({{ item.status }})</td>

        <!-- Заведующий: назначить инженера -->
        <td v-if="currentUser?.role === 'Head'">
          <div v-if="isOpen(item)" class="actions">
            <label :for="`engineer-${item.id}`" class="visually-hidden">Инженер для {{ item.number }}</label>
            <select :id="`engineer-${item.id}`" v-model.number="selectedEngineer[item.id]">
              <option :value="undefined" disabled>инженер…</option>
              <option v-for="e in engineers" :key="e.id" :value="e.id">{{ e.name }}</option>
            </select>
            <button
              type="button"
              :disabled="busyId === item.id || !selectedEngineer[item.id]"
              @click="onAssign(item)"
            >
              Назначить
            </button>
          </div>
        </td>

        <!-- Инженер: сменить статус своей заявки -->
        <td v-else-if="currentUser?.role === 'Engineer'">
          <div class="actions">
            <button
              v-for="next in nextStatuses[item.status] ?? []"
              :key="next.status"
              type="button"
              :disabled="busyId === item.id"
              @click="emit('status', item.id, next.status)"
            >
              {{ next.label }}
            </button>
          </div>
        </td>
      </tr>
    </tbody>
  </table>
</template>

<style scoped>
table {
  width: 100%;
  border-collapse: collapse;
}

th,
td {
  border: 1px solid #999;
  padding: 6px 10px;
  text-align: left;
  vertical-align: top;
}

.description {
  color: #555;
  font-size: 0.9em;
  white-space: pre-wrap;
  word-break: break-word;
}

.actions {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
}

.visually-hidden {
  position: absolute;
  width: 1px;
  height: 1px;
  overflow: hidden;
  clip: rect(0 0 0 0);
}
</style>
