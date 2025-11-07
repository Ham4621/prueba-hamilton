<template>
  <div class="main-container">
    <PageHeader />
    
    <OrderFilters
      v-model:filters="filters"
      :suppliers="suppliers"
      :estados="estados"
      :loading="loading"
      @search="buscarPedidos"
      @clear="clearFilters"
    />

    <OrderStats :stats="stats" />

    <ResultsSection
      :loading="loading"
      :has-searched="hasSearched"
      :orders="orders"
      :suppliers="suppliers"
      :estados="estados"
      :tipos-pedido="tiposPedido"
      @view-detail="showOrderDetail"
      @export-excel="exportToExcel"
      @export-pdf="exportToPDF"
      @print="printReport"
    />

    <OrderDetailModal
      :order="selectedOrder"
      :suppliers="suppliers"
      :estados="estados"
      :tipos-pedido="tiposPedido"
    />
  </div>
</template>

<script>
import { authService } from './services/authService'
import { pedidosService } from './services/pedidosService'
import { catalogosService } from './services/catalogosService'
import { exportToExcel, exportToPDF } from './utils/exporters'
import { getDefaultFilters, initializeFilterDates, getSampleOrders } from './utils/constants'
import PageHeader from './components/PageHeader.vue'
import OrderFilters from './components/OrderFilters.vue'
import OrderStats from './components/OrderStats.vue'
import ResultsSection from './components/ResultsSection.vue'
import OrderDetailModal from './components/OrderDetailModal.vue'

export default {
  name: 'App',
  components: {
    PageHeader,
    OrderFilters,
    OrderStats,
    ResultsSection,
    OrderDetailModal
  },
  data() {
    return {
      loading: false,
      hasSearched: false,
      token: null,
      orders: [],
      suppliers: [],
      estados: [],
      tiposPedido: [],
      selectedOrder: null,
      filters: getDefaultFilters()
    }
  },
  computed: {
    stats() {
      return {
        totalOrders: this.orders.length,
        totalAmount: this.orders.reduce((sum, order) => sum + (order.monto_total || 0), 0),
        completedOrders: this.orders.filter(o => o.id_estado_pedido === 1).length,
        pendingOrders: this.orders.filter(o => o.id_estado_pedido === 2).length
      }
    }
  },
  mounted() {
    initializeFilterDates(this.filters)
    this.authenticate()
  },
  methods: {
    async authenticate() {
      try {
        this.token = await authService.getToken()
        await this.loadCatalogs()
      } catch (error) {
        console.error('Error de autenticación:', error)
        alert('Error al autenticar. Por favor, verifique las credenciales.')
      }
    },
    
    async loadCatalogs() {
      try {
        this.suppliers = await catalogosService.obtenerProveedores()
        this.estados = await catalogosService.obtenerEstados()
        this.tiposPedido = await catalogosService.obtenerTiposPedido()
      } catch (error) {
        console.error('Error al cargar catálogos:', error)
      }
    },
    
    async buscarPedidos() {
      if (!this.filters.year) {
        alert('Por favor seleccione un año para realizar la búsqueda.')
        return
      }

      if (!this.token) {
        await this.authenticate()
      }

      this.loading = true
      this.hasSearched = true

      try {
        this.orders = await pedidosService.buscarPedidos(this.filters)
      } catch (error) {
        console.error('Error al buscar pedidos:', error)
        this.orders = getSampleOrders()
        alert('Error al conectar con la API. Se muestran datos de ejemplo.')
      } finally {
        this.loading = false
      }
    },
    
    showOrderDetail(order) {
      this.selectedOrder = order
      const modal = new bootstrap.Modal(document.getElementById('orderDetailModal'))
      modal.show()
    },
    
    clearFilters() {
      this.filters = getDefaultFilters()
      initializeFilterDates(this.filters)
      this.orders = []
      this.hasSearched = false
    },
    
    exportToExcel() {
      if (!this.orders || this.orders.length === 0) {
        alert('No hay pedidos para exportar. Realice una búsqueda primero.')
        return
      }
      exportToExcel(this.orders, this.suppliers, this.estados, this.tiposPedido)
    },
    
    exportToPDF() {
      if (!this.orders || this.orders.length === 0) {
        alert('No hay pedidos para exportar. Realice una búsqueda primero.')
        return
      }
      exportToPDF(this.orders, this.suppliers, this.estados, this.tiposPedido, this.stats)
    },
    
    printReport() {
      window.print()
    }
  }
}
</script>

<style scoped>
.main-container {
  background: white;
  border-radius: 12px;
  box-shadow: 0 4px 20px rgba(13, 75, 118, 0.1);
  padding: 30px;
  margin-bottom: 20px;
}
</style>
