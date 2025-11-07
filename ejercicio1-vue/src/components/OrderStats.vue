<template>
  <div class="stats-cards" v-if="stats.totalOrders > 0">
    <div class="stat-card">
      <div class="stat-number">{{ stats.totalOrders }}</div>
      <div class="stat-label">Total de Pedidos</div>
    </div>
    <div class="stat-card">
      <div class="stat-number">${{ formatCurrency(stats.totalAmount) }}</div>
      <div class="stat-label">Monto Total</div>
    </div>
    <div class="stat-card">
      <div class="stat-number">{{ stats.completedOrders }}</div>
      <div class="stat-label">Pedidos Completos</div>
    </div>
    <div class="stat-card">
      <div class="stat-number">{{ stats.pendingOrders }}</div>
      <div class="stat-label">Pedidos Pendientes</div>
    </div>
  </div>
</template>

<script>
import { formatters } from '../utils/formatters'

export default {
  name: 'OrderStats',
  props: {
    stats: {
      type: Object,
      required: true
    }
  },
  methods: {
    formatCurrency(value) {
      return formatters.formatCurrency(value)
    }
  }
}
</script>

<style scoped>
.stats-cards {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 20px;
  margin-bottom: 30px;
}

.stat-card {
  background: linear-gradient(135deg, #0D4B76 0%, #1A6B9F 100%);
  color: white;
  padding: 20px;
  border-radius: 12px;
  text-align: center;
  box-shadow: 0 4px 15px rgba(13, 75, 118, 0.3);
}

.stat-number {
  font-size: 2rem;
  font-weight: 700;
  margin-bottom: 5px;
}

.stat-label {
  font-size: 0.9rem;
  opacity: 0.9;
}
</style>

