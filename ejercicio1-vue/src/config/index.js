// Configuración centralizada desde variables de entorno
export const config = {
  api: {
    baseURL: import.meta.env.VITE_API_BASE_URL || 'http://108.60.201.12/WebApiLicitacionesCaasim',
    username: import.meta.env.VITE_API_USERNAME || 'admin',
    password: import.meta.env.VITE_API_PASSWORD || 'admin'
  }
}

