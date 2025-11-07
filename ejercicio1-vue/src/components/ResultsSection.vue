<template>
  <div class="results-section">
    <div class="results-header">
      <h3 class="results-title">
        <i class="fas fa-table"></i>
        Resultados de la Consulta
      </h3>
      <div class="export-buttons" v-if="orders.length > 0">
        <button type="button" class="btn btn-success" @click="$emit('export-excel')">
          <i class="fas fa-file-excel"></i>
          Exportar a Excel
        </button>
        <button type="button" class="btn btn-warning" @click="$emit('export-pdf')">
          <i class="fas fa-file-pdf"></i>
          Exportar a PDF
        </button>
        <button type="button" class="btn btn-info" @click="$emit('print')">
          <i class="fas fa-print"></i>
          Imprimir
        </button>
      </div>
    </div>

    <LoadingSpinner v-if="loading" />

    <NoResults v-else-if="!loading && orders.length === 0 && hasSearched" />

    <OrderTable
      v-else-if="orders.length > 0"
      :orders="orders"
      :suppliers="suppliers"
      :estados="estados"
      :tipos-pedido="tiposPedido"
      @view-detail="$emit('view-detail', $event)"
    />

    <div v-else class="alert alert-info">
      <i class="fas fa-info-circle"></i>
      Seleccione un año y haga clic en "Buscar" para consultar los pedidos.
    </div>
  </div>
</template>

<script>
import LoadingSpinner from './LoadingSpinner.vue'
import NoResults from './NoResults.vue'
import OrderTable from './OrderTable.vue'

export default {
  name: 'ResultsSection',
  components: {
    LoadingSpinner,
    NoResults,
    OrderTable
  },
  props: {
    loading: {
      type: Boolean,
      default: false
    },
    hasSearched: {
      type: Boolean,
      default: false
    },
    orders: {
      type: Array,
      default: () => []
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
  emits: ['export-excel', 'export-pdf', 'print', 'view-detail']
}
</script>

<style scoped>
.results-section {
  background: white;
  border-radius: 12px;
  padding: 25px;
  box-shadow: 0 2px 10px rgba(0,0,0,0.1);
}

.results-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
  flex-wrap: wrap;
  gap: 15px;
}

.results-title {
  color: #0D4B76;
  font-weight: 600;
  font-size: 1.4rem;
  margin: 0;
  display: flex;
  align-items: center;
  gap: 10px;
}

.export-buttons {
  display: flex;
  gap: 10px;
  flex-wrap: wrap;
}
</style>

