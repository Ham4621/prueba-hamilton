<template>
  <div class="modal fade" id="orderDetailModal" tabindex="-1">
    <div class="modal-dialog modal-xl">
      <div class="modal-content">
        <div class="modal-header">
          <h5 class="modal-title">Detalle del Pedido</h5>
          <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
        </div>
        <div class="modal-body" v-if="order">
          <div class="row">
            <div class="col-md-6">
              <h6 class="text-primary mb-3">Información General</h6>
              <div class="detail-row">
                <span class="detail-label">Folio:</span>
                <span class="detail-value">{{ order.folio }}</span>
              </div>
              <div class="detail-row">
                <span class="detail-label">Fecha:</span>
                <span class="detail-value">{{ formatDate(order.fecha_pedido) }}</span>
              </div>
              <div class="detail-row">
                <span class="detail-label">Tipo:</span>
                <span class="detail-value">{{ getTipoPedido(order.id_tipo_pedido) }}</span>
              </div>
              <div class="detail-row">
                <span class="detail-label">Iniciales:</span>
                <span class="detail-value">{{ order.iniciales || '-' }}</span>
              </div>
              <div class="detail-row">
                <span class="detail-label">Estado:</span>
                <span class="detail-value">{{ getEstado(order.id_estado_pedido) }}</span>
              </div>
            </div>
            <div class="col-md-6">
              <h6 class="text-primary mb-3">Información del Proveedor</h6>
              <div class="detail-row">
                <span class="detail-label">Proveedor:</span>
                <span class="detail-value">{{ getProveedor(order.id_proveedor) }}</span>
              </div>
              <div class="detail-row">
                <span class="detail-label">R.F.C:</span>
                <span class="detail-value">{{ getProveedorRFC(order.id_proveedor) }}</span>
              </div>
            </div>
          </div>
          
          <hr class="my-4">
          
          <div class="row">
            <div class="col-md-6">
              <div class="detail-row">
                <span class="detail-label">Subtotal:</span>
                <span class="detail-value">${{ formatCurrency(order.subtotal) }}</span>
              </div>
            </div>
            <div class="col-md-6">
              <div class="detail-row">
                <span class="detail-label">Total:</span>
                <span class="detail-value fw-bold">${{ formatCurrency(order.monto_total) }}</span>
              </div>
            </div>
          </div>
          
          <hr class="my-4">
          
          <div class="row">
            <div class="col-12">
              <h6 class="text-primary mb-3">Información Adicional</h6>
              <div class="detail-row">
                <span class="detail-label">Observaciones:</span>
                <span class="detail-value">{{ order.observaciones || '-' }}</span>
              </div>
            </div>
          </div>
        </div>
        <div class="modal-footer">
          <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cerrar</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { formatters } from '../utils/formatters'
import { helpers } from '../utils/helpers'

export default {
  name: 'OrderDetailModal',
  props: {
    order: {
      type: Object,
      default: null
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
    }
  }
}
</script>

<style scoped>
.modal-header {
  background: linear-gradient(135deg, #0D4B76 0%, #1A6B9F 100%);
  color: white;
  border-bottom: none;
}

.modal-title {
  font-weight: 600;
}

.btn-close {
  filter: invert(1);
}

.detail-row {
  display: flex;
  justify-content: space-between;
  padding: 10px 0;
  border-bottom: 1px solid #E9ECEF;
}

.detail-label {
  font-weight: 600;
  color: #0D4B76;
}

.detail-value {
  color: #2C3E50;
}
</style>

