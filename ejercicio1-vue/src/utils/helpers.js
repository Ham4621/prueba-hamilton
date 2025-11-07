export const helpers = {
  getProveedor(suppliers, id) {
    const prov = suppliers.find(p => p.id_proveedor === id)
    return prov ? prov.razon_social : '-'
  },
  
  getProveedorRFC(suppliers, id) {
    const prov = suppliers.find(p => p.id_proveedor === id)
    return prov ? prov.rfc : '-'
  },
  
  getEstado(estados, id) {
    const estado = estados.find(e => e.id_estado_pedido === id)
    return estado ? estado.descripcion : '-'
  },
  
  getTipoPedido(tiposPedido, id) {
    const tipo = tiposPedido.find(t => t.id_tipo_pedido === id)
    return tipo ? tipo.descripcion : '-'
  },
  
  getStatusBadgeClass(id) {
    const statusClass = {
      1: 'status-completed',
      2: 'status-pending',
      3: 'status-partial'
    }
    return `status-badge ${statusClass[id] || 'status-pending'}`
  }
}

