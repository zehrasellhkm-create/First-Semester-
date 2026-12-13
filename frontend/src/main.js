import { createApp } from 'vue'
import App from './App.vue'
import { router } from './router.js'
import { loadCurrentUser } from './authStore.js'

// Сначала узнаём, кто вошёл (cookie), потом показываем экраны
loadCurrentUser().finally(() => {
  const app = createApp(App)
  app.use(router)
  app.mount('#app')
})
