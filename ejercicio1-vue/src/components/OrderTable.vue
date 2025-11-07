<template>
  <div class="table-container">
    <table class="table table-striped table-hover">
      <thead>
        <tr>
          <th>Folio</th>
          <th>Fecha Pedido</th>
          <th>Tipo</th>
          <th>Iniciales</th>
          <th>Proveedor</th>
          <th>R.F.C</th>
          <th>Monto Total</th>
          <th>Estado</th>
          <th>Acciones</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="order in orders" :key="order.id_pedido">
          <td>{{ order.folio }}</td>
          <td>{{ formatDate(order.fecha_pedido) }}</td>
          <td>
            <span class="badge bg-secondary">{{ getTipoPedido(order.id_tipo_pedido) }}</span>
          </td>
          <td>{{ order.iniciales || '-' }}</td>
          <td>{{ getProveedor(order.id_proveedor) }}</td>
          <td>{{ getProveedorRFC(order.id_proveedor) }}</td>
          <td>${{ formatCurrency(order.monto_total) }}</td>
          <td>
            <span :class="getStatusBadgeClass(order.id_estado_pedido)">
              {{ getEstado(order.id_estado_pedido) }}
            </span>
          </td>
          <td>
            <button class="btn btn-info btn-sm" @click="$emit('view-detail', order)" title="Ver Detalle">
              <i class="fas fa-eye"></i>
            </button>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script>
import { formatters } from '../utils/formatters'
import { helpers } from '../utils/helpers'

export default {
  name: 'OrderTable',
  props: {
    orders: {
      type: Array,
      required: true
    },
    suppliers: {
      type: Array,
      default: () => []
    },
    estados: {
      type: Array,
      default: () => []
    },
    tiposPedido: {
      type: Array,
      default: () => []
    }
  },
  emits: ['view-detail'],
  methods: {
    formatDate(dateString) {
      return formatters.formatDate(dateString)
    },
    formatCurrency(value) {
      return formatters.formatCurrency(value)
    },
    getProveedor(id) {
      return helpers.getProveedor(this.suppliers, id)
    },
    getProveedorRFC(id) {
      return helpers.getProveedorRFC(this.suppliers, id)
    },
    getEstado(id) {
      return helpers.getEstado(this.estados, id)
    },
    getTipoPedido(id) {
      return helpers.getTipoPedido(this.tiposPedido, id)
    },
    getStatusBadgeClass(id) {
      return helpers.getStatusBadgeClass(id)
    }
  }
}
</script>

<style scoped>
.table-container {
  background: white;
  border-radius: 12px;
  overflow: hidden;
  box-shadow: 0 2px 10px rgba(0,0,0,0.1);
}

.table thead th {
  background: linear-gradient(135deg, #0D4B76 0%, #1A6B9F 100%);
  color: white;
  border: none;
  padding: 15px 10px;
  font-weight: 600;
  text-align: center;
}

.table tbody td {
  padding: 12px 10px;
  vertical-align: middle;
  border-bottom: 1px solid #E9ECEF;
  text-align: center;
}

.table tbody tr:hover {
  background-color: #F8F9FA;
}

.status-badge {
  padding: 6px 12px;
  border-radius: 20px;
  font-size: 0.8rem;
  font-weight: 600;
  text-transform: uppercase;
}

.status-completed {
  background: #D4EDDA;
  color: #155724;
}

.status-pending {
  background: #FFF3CD;
  color: #856404;
}

.status-partial {
  background: #CCE5FF;
  color: #004085;
}
</style>

