/**
 * Constantes y datos de ejemplo
 */

export const DEFAULT_FILTERS = {
  year: '2024',
  folio: '',
  supplier: '',
  status: '',
  dateFrom: '',
  dateTo: ''
}

export function getDefaultFilters() {
  const currentYear = new Date().getFullYear()
  return {
    ...DEFAULT_FILTERS,
    dateFrom: `${currentYear}-01-01`,
    dateTo: `${currentYear}-12-31`
  }
}

export function initializeFilterDates(filters) {
  const currentYear = new Date().getFullYear()
  filters.dateFrom = `${currentYear}-01-01`
  filters.dateTo = `${currentYear}-12-31`
  return filters
}

export function getSampleOrders() {
  return [
    {
      id_pedido: 1,
      folio: 'PED-2024-001',
      fecha_pedido: '2024-01-15',
      id_tipo_pedido: 1,
      iniciales: 'JGH',
      id_proveedor: 1,
      monto_total: 6275.00,
      subtotal: 5409.48,
      id_estado_pedido: 1,
      observaciones: 'Entrega completa en tiempo'
    }
  ]
}

