import { createApp } from 'vue'
import App from './App.vue'
import '../shared/theme.css'
import { attachImageFallback } from '../shared/imageFallback.js'

const app = createApp(App)
app.onUnmount(attachImageFallback(document.querySelector('#app'), import.meta.env.BASE_URL))
app.mount('#app')
