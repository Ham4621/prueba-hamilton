<template>
  <div class="page-header">
    <h1 class="page-title">
      <i class="fas fa-search"></i>
      Consulta de Pedidos
    </h1>
    <p class="page-subtitle">
      Consulte y analice todas las órdenes de pedido de compras con información detallada y filtros avanzados
    </p>
  </div>
</template>

<script>
export default {
  name: 'PageHeader'
}
</script>

<style scoped>
.page-header {
  background: linear-gradient(135deg, #0D4B76 0%, #1A6B9F 100%);
  color: white;
  padding: 25px;
  border-radius: 12px;
  margin-bottom: 30px;
  box-shadow: 0 4px 15px rgba(13, 75, 118, 0.3);
}

.page-title {
  font-size: 2rem;
  font-weight: 600;
  margin: 0;
  display: flex;
  align-items: center;
  gap: 15px;
}

.page-subtitle {
  font-size: 1.1rem;
  opacity: 0.9;
  margin: 10px 0 0 0;
}
</style>

