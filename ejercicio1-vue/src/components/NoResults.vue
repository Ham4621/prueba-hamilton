<template>
  <div class="no-results">
    <i class="fas fa-search fa-3x text-muted mb-3"></i>
    <h4>No se encontraron resultados</h4>
    <p>Intente modificar los filtros de búsqueda para obtener resultados.</p>
  </div>
</template>

<script>
export default {
  name: 'NoResults'
}
</script>

<style scoped>
.no-results {
  text-align: center;
  padding: 40px;
  color: #6C757D;
}
</style>

