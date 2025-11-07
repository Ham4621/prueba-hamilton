<template>
  <div class="container mt-5">
    <div class="row justify-content-center">
      <div class="col-md-10">
        <div class="card shadow">
          <div class="card-header bg-primary text-white">
            <h3 class="mb-0">
              <i class="fas fa-robot me-2"></i>
              Análisis de Requerimientos con IA
            </h3>
          </div>
          <div class="card-body">
            <div class="mb-4">
              <label for="especificacion" class="form-label fw-bold">
                Especificación del Software
              </label>
              <textarea
                id="especificacion"
                class="form-control"
                v-model="especificacion"
                rows="8"
                placeholder="Ingrese la especificación completa del software que requiere. Por ejemplo: 'Necesito un sistema de gestión de inventario para una tienda de ropa que permita registrar productos, controlar stock, generar reportes de ventas y gestionar proveedores.'"
              ></textarea>
              <small class="text-muted">
                Describa de manera detallada el software que necesita analizar
              </small>
            </div>

            <div class="mb-3">
              <button
                class="btn btn-primary btn-lg"
                @click="analizarRequerimientos"
                :disabled="loading || !especificacion.trim()"
              >
                <i class="fas fa-magic me-2"></i>
                {{ loading ? 'Analizando...' : 'Analizar Requerimientos' }}
              </button>
            </div>

            <!-- Loading -->
            <div v-if="loading" class="text-center my-5">
              <div class="spinner-border text-primary" role="status">
                <span class="visually-hidden">Cargando...</span>
              </div>
              <p class="mt-3">La IA está analizando su especificación...</p>
            </div>

            <!-- Resultados -->
            <div v-if="resultados && !loading" class="mt-4">
              <div class="alert alert-success">
                <i class="fas fa-check-circle me-2"></i>
                Análisis completado exitosamente
              </div>

              <!-- Procesos -->
              <div class="card mb-3" v-for="proceso in resultados.procesos" :key="proceso.id_proceso">
                <div class="card-header bg-info text-white">
                  <h5 class="mb-0">
                    <i class="fas fa-project-diagram me-2"></i>
                    Proceso: {{ proceso.nombre }}
                  </h5>
                </div>
                <div class="card-body">
                  <p><strong>Descripción:</strong> {{ proceso.descripcion }}</p>
                  
                  <!-- Subprocesos -->
                  <div v-if="proceso.subprocesos && proceso.subprocesos.length > 0">
                    <h6 class="mt-3 mb-2">Subprocesos:</h6>
                    <div class="card mb-2" v-for="subproceso in proceso.subprocesos" :key="subproceso.id_subproceso">
                      <div class="card-body bg-light">
                        <h6>
                          <i class="fas fa-layer-group me-2"></i>
                          {{ subproceso.nombre }}
                        </h6>
                        <p class="mb-2"><small>{{ subproceso.descripcion }}</small></p>
                        
                        <!-- Casos de Uso -->
                        <div v-if="subproceso.casos_uso && subproceso.casos_uso.length > 0">
                          <h6 class="mt-2 mb-2">Casos de Uso:</h6>
                          <div class="ms-3" v-for="casoUso in subproceso.casos_uso" :key="casoUso.id_caso_uso">
                            <div class="card mb-2">
                              <div class="card-body">
                                <h6 class="text-primary">
                                  <i class="fas fa-tasks me-2"></i>
                                  {{ casoUso.nombre }}
                                </h6>
                                <p><small>{{ casoUso.descripcion }}</small></p>
                                <div class="row">
                                  <div class="col-md-6">
                                    <p class="mb-1"><strong>Actor Principal:</strong> {{ casoUso.actor_principal || 'N/A' }}</p>
                                    <p class="mb-1"><strong>Tipo:</strong> {{ getTipoCasoUso(casoUso.tipo_caso_uso) }}</p>
                                  </div>
                                  <div class="col-md-6">
                                    <p class="mb-1"><strong>Precondiciones:</strong> {{ casoUso.precondiciones || 'N/A' }}</p>
                                    <p class="mb-1"><strong>Postcondiciones:</strong> {{ casoUso.postcondiciones || 'N/A' }}</p>
                                  </div>
                                </div>
                                <div v-if="casoUso.criterios_de_aceptacion">
                                  <p class="mb-0"><strong>Criterios de Aceptación:</strong></p>
                                  <small>{{ casoUso.criterios_de_aceptacion }}</small>
                                </div>
                              </div>
                            </div>
                          </div>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            </div>

            <!-- Error -->
            <div v-if="error" class="alert alert-danger mt-4">
              <i class="fas fa-exclamation-triangle me-2"></i>
              {{ error }}
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import axios from 'axios'

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

export default {
  name: 'App',
  data() {
    return {
      especificacion: '',
      loading: false,
      resultados: null,
      error: null
    }
  },
  methods: {
    async analizarRequerimientos() {
      if (!this.especificacion.trim()) {
        alert('Por favor, ingrese una especificación')
        return
      }

      this.loading = true
      this.error = null
      this.resultados = null

      try {
        const response = await axios.post(`${API_BASE_URL}/api/analisis/analizar`, {
          especificacion: this.especificacion
        })

        this.resultados = response.data
      } catch (error) {
        console.error('Error:', error)
        this.error = error.response?.data?.message || 'Error al analizar los requerimientos. Por favor, intente nuevamente.'
      } finally {
        this.loading = false
      }
    },
    
    getTipoCasoUso(tipo) {
      const tipos = {
        1: 'Funcional',
        2: 'No Funcional',
        3: 'Sistema'
      }
      return tipos[tipo] || 'N/A'
    }
  }
}
</script>

<style scoped>
.card {
  border: none;
  border-radius: 10px;
}

.card-header {
  border-radius: 10px 10px 0 0 !important;
}

textarea {
  resize: vertical;
}

.btn-primary {
  background: linear-gradient(135deg, #0d6efd 0%, #0a58ca 100%);
  border: none;
  padding: 12px 30px;
  font-weight: 600;
}

.btn-primary:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 8px rgba(0,0,0,0.2);
}

.btn-primary:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}
</style>

