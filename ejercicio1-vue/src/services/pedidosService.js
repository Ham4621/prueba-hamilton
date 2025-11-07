import axios from 'axios'
import { config } from '../config'

export const pedidosService = {
  async buscarPedidos(filters = {}) {
    try {
      const params = {
        startRowIndex: 1,
        maximumRows: 100,
        OrderBy: 'pedido.id_pedido DESC'
      }

      const conditions = []
      
      if (filters.status) {
        conditions.push(`pedido.id_estado_pedido=${filters.status}`)
      }
      
      if (filters.supplier) {
        conditions.push(`pedido.id_proveedor=${filters.supplier}`)
      }
      
      if (filters.folio) {
        conditions.push(`pedido.folio LIKE '%${filters.folio}%'`)
      }
      
      if (conditions.length > 0) {
        params.Where = conditions.join(' AND ')
      }

      const response = await axios.get(`${config.api.baseURL}/api/pedido/ListaSelAll`, { params })
      
      let ordersData = response.data || []
      
      if (response.data && typeof response.data === 'object' && !Array.isArray(response.data)) {
        ordersData = response.data.Row || response.data.rows || []
      }

      // Filtrar por fecha y año en el cliente si es necesario
      if (filters.dateFrom || filters.dateTo || filters.year) {
        ordersData = ordersData.filter(order => {
          const fecha = new Date(order.fecha_pedido)
          
          if (filters.dateFrom && fecha < new Date(filters.dateFrom)) return false
          if (filters.dateTo && fecha > new Date(filters.dateTo)) return false
          if (filters.year && fecha.getFullYear().toString() !== filters.year) return false
          
          return true
        })
      }
      
      return ordersData
    } catch (error) {
      console.error('Error al buscar pedidos:', error)
      throw error
    }
  },

  async obtenerPedidoPorId(id) {
    try {
      const response = await axios.get(`${config.api.baseURL}/api/pedido/Get`, {
        params: { id }
      })
      return response.data
    } catch (error) {
      console.error('Error al obtener pedido:', error)
      throw error
    }
  }
}

