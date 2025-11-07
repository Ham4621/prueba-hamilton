using Microsoft.AspNetCore.Mvc;
using Backend.DTOs;
using Backend.Services;

[ApiController]
[Route("api/[controller]")]
public class AnalisisController : ControllerBase
{
    private readonly IAnalisisService _analisisService;
    private readonly ILogger<AnalisisController> _logger;

    public AnalisisController(
        IAnalisisService analisisService,
        ILogger<AnalisisController> logger)
    {
        _analisisService = analisisService;
        _logger = logger;
    }

    [HttpPost("analizar")]
    public async Task<IActionResult> AnalizarRequerimientos([FromBody] AnalisisRequestDto request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var resultado = await _analisisService.AnalizarRequerimientosAsync(request.Especificacion);

            // Mapear a formato snake_case para compatibilidad con frontend
            var respuesta = new
            {
                procesos = resultado.Procesos.Select(p => new
                {
                    id_proceso = p.IdProceso,
                    nombre = p.Nombre,
                    descripcion = p.Descripcion,
                    subprocesos = p.Subprocesos.Select(s => new
                    {
                        id_subproceso = s.IdSubproceso,
                        nombre = s.Nombre,
                        descripcion = s.Descripcion,
                        casos_uso = s.CasosUso.Select(c => new
                        {
                            id_caso_uso = c.IdCasoUso,
                            nombre = c.Nombre,
                            descripcion = c.Descripcion,
                            actor_principal = c.ActorPrincipal,
                            tipo_caso_uso = c.TipoCasoUso,
                            precondiciones = c.Precondiciones,
                            postcondiciones = c.Postcondiciones,
                            criterios_de_aceptacion = c.CriteriosDeAceptacion
                        }).ToList()
                    }).ToList()
                }).ToList()
            };

            return Ok(respuesta);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Validación fallida");
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Error en la operación");
            return StatusCode(500, new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado al analizar requerimientos");
            return StatusCode(500, new { message = "Error interno del servidor" });
        }
    }
}


