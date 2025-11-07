using Backend;
using Backend.DTOs;
using Backend.Interfaces;
using Backend.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data.Common;

namespace Backend.Services
{
    public class AnalisisService : IAnalisisService
    {
        private readonly ApplicationDbContext _context;
        private readonly IOpenRouterService _openRouterService;
        private readonly ILogger<AnalisisService> _logger;

        public AnalisisService(
            ApplicationDbContext context,
            IOpenRouterService openRouterService,
            ILogger<AnalisisService> logger)
        {
            _context = context;
            _openRouterService = openRouterService;
            _logger = logger;
        }

        public async Task<AnalisisResponseDto> AnalizarRequerimientosAsync(string especificacion)
        {
            if (string.IsNullOrWhiteSpace(especificacion))
            {
                throw new ArgumentException("La especificación es requerida", nameof(especificacion));
            }

            // Llamar a OpenRouter API
            var analisisIA = await _openRouterService.AnalizarConIAAsync(especificacion);

            if (analisisIA == null || analisisIA.Procesos == null || analisisIA.Procesos.Count == 0)
            {
                throw new InvalidOperationException("La IA no pudo generar un análisis válido");
            }

            try
            {
                // Guardar en base de datos
                var procesosGuardados = await GuardarAnalisisAsync(analisisIA);

                // Mapear a DTOs
                return MapearAResponseDto(procesosGuardados);
            }
            catch (Exception ex) when (EsErrorBaseDatos(ex))
            {
                _logger.LogError(ex, "No se pudo guardar el análisis en la base de datos. Se devolverá el resultado en memoria.");
                return MapearAnalisisADto(analisisIA);
            }
        }

        private async Task<List<Proceso>> GuardarAnalisisAsync(AnalisisIADto analisis)
        {
            var procesosGuardados = new List<Proceso>();

            foreach (var procesoIA in analisis.Procesos)
            {
                var proceso = new Proceso
                {
                    Nombre = procesoIA.Nombre,
                    Descripcion = procesoIA.Descripcion
                };

                _context.Procesos.Add(proceso);
                await _context.SaveChangesAsync();

                if (procesoIA.Subprocesos != null)
                {
                    foreach (var subprocesoIA in procesoIA.Subprocesos)
                    {
                        var subproceso = new Subproceso
                        {
                            IdProceso = proceso.IdProceso,
                            Nombre = subprocesoIA.Nombre,
                            Descripcion = subprocesoIA.Descripcion
                        };

                        _context.Subprocesos.Add(subproceso);
                        await _context.SaveChangesAsync();

                        if (subprocesoIA.CasosUso != null)
                        {
                            foreach (var casoUsoIA in subprocesoIA.CasosUso)
                            {
                                var casoUso = new CasoUso
                                {
                                    IdSubproceso = subproceso.IdSubproceso,
                                    Nombre = casoUsoIA.Nombre,
                                    Descripcion = casoUsoIA.Descripcion,
                                    ActorPrincipal = casoUsoIA.ActorPrincipal,
                                    TipoCasoUso = casoUsoIA.TipoCasoUso,
                                    Precondiciones = casoUsoIA.Precondiciones,
                                    Postcondiciones = casoUsoIA.Postcondiciones,
                                    CriteriosDeAceptacion = casoUsoIA.CriteriosDeAceptacion
                                };

                                _context.CasosUso.Add(casoUso);
                            }
                        }
                    }
                }

                await _context.SaveChangesAsync();

                // Cargar datos guardados para respuesta
                var procesoCompleto = await _context.Procesos
                    .Include(p => p.Subprocesos)
                        .ThenInclude(s => s.CasosUso)
                    .FirstOrDefaultAsync(p => p.IdProceso == proceso.IdProceso);

                if (procesoCompleto != null)
                {
                    procesosGuardados.Add(procesoCompleto);
                }
            }

            return procesosGuardados;
        }

        private static bool EsErrorBaseDatos(Exception ex)
        {
            if (ex is SqlException || ex is DbException)
            {
                return true;
            }

            if (ex is DbUpdateException dbUpdateException && dbUpdateException.InnerException != null)
            {
                return EsErrorBaseDatos(dbUpdateException.InnerException);
            }

            if (ex.InnerException != null)
            {
                return EsErrorBaseDatos(ex.InnerException);
            }

            return false;
        }

        private AnalisisResponseDto MapearAResponseDto(List<Proceso> procesos)
        {
            return new AnalisisResponseDto
            {
                Procesos = procesos.Select(p => new ProcesoDto
                {
                    IdProceso = p.IdProceso,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Subprocesos = p.Subprocesos.Select(s => new SubprocesoDto
                    {
                        IdSubproceso = s.IdSubproceso,
                        Nombre = s.Nombre,
                        Descripcion = s.Descripcion,
                        CasosUso = s.CasosUso.Select(c => new CasoUsoDto
                        {
                            IdCasoUso = c.IdCasoUso,
                            Nombre = c.Nombre,
                            Descripcion = c.Descripcion,
                            ActorPrincipal = c.ActorPrincipal,
                            TipoCasoUso = c.TipoCasoUso,
                            Precondiciones = c.Precondiciones,
                            Postcondiciones = c.Postcondiciones,
                            CriteriosDeAceptacion = c.CriteriosDeAceptacion
                        }).ToList()
                    }).ToList()
                }).ToList()
            };
        }

        private AnalisisResponseDto MapearAnalisisADto(AnalisisIADto analisisIA)
        {
            return new AnalisisResponseDto
            {
                Procesos = analisisIA.Procesos.Select(procesoIA => new ProcesoDto
                {
                    IdProceso = 0,
                    Nombre = procesoIA.Nombre,
                    Descripcion = procesoIA.Descripcion,
                    Subprocesos = (procesoIA.Subprocesos ?? new List<SubprocesoIADto>()).Select(subprocesoIA => new SubprocesoDto
                    {
                        IdSubproceso = 0,
                        Nombre = subprocesoIA.Nombre,
                        Descripcion = subprocesoIA.Descripcion,
                        CasosUso = (subprocesoIA.CasosUso ?? new List<CasoUsoIADto>()).Select(casoUsoIA => new CasoUsoDto
                        {
                            IdCasoUso = 0,
                            Nombre = casoUsoIA.Nombre,
                            Descripcion = casoUsoIA.Descripcion,
                            ActorPrincipal = casoUsoIA.ActorPrincipal,
                            TipoCasoUso = casoUsoIA.TipoCasoUso,
                            Precondiciones = casoUsoIA.Precondiciones,
                            Postcondiciones = casoUsoIA.Postcondiciones,
                            CriteriosDeAceptacion = casoUsoIA.CriteriosDeAceptacion
                        }).ToList()
                    }).ToList()
                }).ToList()
            };
        }
    }
}

