// frontend/src/main.js
import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import '../shared/theme.css'
import { attachImageFallback } from '../shared/imageFallback.js'

const app = createApp(App)
app.onUnmount(attachImageFallback(document.querySelector('#app'), import.meta.env.BASE_URL))
app.use(router)
app.mount('#app')
