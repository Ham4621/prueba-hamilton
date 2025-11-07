import axios from 'axios'
import { config } from '../config'

export const authService = {
  async getToken(username = null, password = null) {
    const user = username || config.api.username
    const pass = password || config.api.password
    try {
      const formData = new URLSearchParams()
      formData.append('grant_type', 'password')
      formData.append('username', user)
      formData.append('password', pass)

      const response = await axios.post(`${config.api.baseURL}/oauth/token`, formData, {
        headers: {
          'Content-Type': 'application/x-www-form-urlencoded'
        }
      })

      const token = response.data.access_token
      axios.defaults.headers.common['Authorization'] = `Bearer ${token}`
      
      return token
    } catch (error) {
      console.error('Error de autenticación:', error)
      throw new Error('Error al autenticar. Por favor, verifique las credenciales.')
    }
  }
}

