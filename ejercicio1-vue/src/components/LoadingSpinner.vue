<template>
  <div class="loading-spinner">
    <div class="spinner-border text-primary" role="status">
      <span class="visually-hidden">Cargando...</span>
    </div>
    <p class="mt-3">{{ message }}</p>
  </div>
</template>

<script>
export default {
  name: 'LoadingSpinner',
  props: {
    message: {
      type: String,
      default: 'Buscando pedidos...'
    }
  }
}
</script>

<style scoped>
.loading-spinner {
  text-align: center;
  padding: 40px;
}
</style>

