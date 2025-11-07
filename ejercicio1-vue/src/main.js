import { createApp } from 'vue'
import App from './App.vue'
import axios from 'axios'
import { config } from './config'
import './styles/main.css'

// Configurar axios con base URL desde variables de entorno
axios.defaults.baseURL = config.api.baseURL

const app = createApp(App)
app.mount('#app')

