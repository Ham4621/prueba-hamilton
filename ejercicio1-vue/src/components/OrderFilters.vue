<template>
  <div class="filters-section">
    <h3 class="filters-title">
      <i class="fas fa-filter"></i>
      Filtros de Búsqueda
    </h3>
    
    <div class="row">
      <div class="col-md-3 mb-3">
        <label class="form-label">Año *</label>
        <select class="form-select" v-model="localFilters.year" required>
          <option value="">Seleccione un año</option>
          <option v-for="year in years" :key="year" :value="year">{{ year }}</option>
        </select>
      </div>
      
      <div class="col-md-3 mb-3">
        <label class="form-label">Folio</label>
        <input type="text" class="form-control" v-model="localFilters.folio" placeholder="Ej: PED-2024-001">
      </div>
      
      <div class="col-md-3 mb-3">
        <label class="form-label">Proveedor</label>
        <select class="form-select" v-model="localFilters.supplier">
          <option value="">Todos los proveedores</option>
          <option v-for="prov in suppliers" :key="prov.id_proveedor" :value="prov.id_proveedor">
            {{ prov.razon_social }}
          </option>
        </select>
      </div>
      
      <div class="col-md-3 mb-3">
        <label class="form-label">Estado</label>
        <select class="form-select" v-model="localFilters.status">
          <option value="">Todos los estados</option>
          <option v-for="estado in estados" :key="estado.id_estado_pedido" :value="estado.id_estado_pedido">
            {{ estado.descripcion }}
          </option>
        </select>
      </div>
      
      <div class="col-md-3 mb-3">
        <label class="form-label">Fecha Desde</label>
        <input type="date" class="form-control" v-model="localFilters.dateFrom">
      </div>
      
      <div class="col-md-3 mb-3">
        <label class="form-label">Fecha Hasta</label>
        <input type="date" class="form-control" v-model="localFilters.dateTo">
      </div>
    </div>
    
    <div class="row mt-3">
      <div class="col-12">
        <div class="d-flex gap-3 flex-wrap">
          <button type="button" class="btn btn-primary" @click="handleSearch" :disabled="loading">
            <i class="fas fa-search"></i>
            Buscar
          </button>
          <button type="button" class="btn btn-secondary" @click="handleClear">
            <i class="fas fa-eraser"></i>
            Limpiar Filtros
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'OrderFilters',
  props: {
    filters: {
      type: Object,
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
    loading: {
      type: Boolean,
      default: false
    }
  },
  emits: ['update:filters', 'search', 'clear'],
  data() {
    return {
      years: [2024, 2023, 2022, 2021, 2020]
    }
  },
  computed: {
    localFilters: {
      get() {
        return this.filters
      },
      set(value) {
        this.$emit('update:filters', value)
      }
    }
  },
  methods: {
    handleSearch() {
      this.$emit('search')
    },
    handleClear() {
      this.$emit('clear')
    }
  }
}
</script>

<style scoped>
.filters-section {
  background: #F8F9FA;
  border: 2px solid #E9ECEF;
  border-radius: 12px;
  padding: 25px;
  margin-bottom: 30px;
}

.filters-title {
  color: #0D4B76;
  font-weight: 600;
  font-size: 1.3rem;
  margin-bottom: 20px;
  display: flex;
  align-items: center;
  gap: 10px;
}

.form-label {
  font-weight: 600;
  color: #0D4B76;
  margin-bottom: 8px;
}

.btn-primary {
  background: linear-gradient(135deg, #0D4B76 0%, #1A6B9F 100%);
  border: none;
  border-radius: 8px;
  padding: 12px 25px;
  font-weight: 600;
}
</style>

