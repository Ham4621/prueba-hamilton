export const catalogosService = {
  async obtenerProveedores() {
    // Por ahora retornamos datos mock, pero aquí se puede conectar a la API real
    return [
      { id_proveedor: 1, razon_social: 'Distribuidora Industrial del Centro S.A. de C.V.', rfc: 'DIC850315ABC' },
      { id_proveedor: 2, razon_social: 'Suministros Técnicos Hidalgo S.A. de C.V.', rfc: 'STH920428DEF' }
    ]
  },

  async obtenerEstados() {
    return [
      { id_estado_pedido: 1, descripcion: 'Completo' },
      { id_estado_pedido: 2, descripcion: 'Pendiente' },
      { id_estado_pedido: 3, descripcion: 'Parcial' }
    ]
  },

  async obtenerTiposPedido() {
    return [
      { id_tipo_pedido: 1, descripcion: 'Normal' },
      { id_tipo_pedido: 2, descripcion: 'Urgente' },
      { id_tipo_pedido: 3, descripcion: 'Programado' },
      { id_tipo_pedido: 4, descripcion: 'Especial' }
    ]
  }
}

