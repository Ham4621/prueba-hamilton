namespace Backend.DTOs
{
    public class AnalisisResponseDto
    {
        public List<ProcesoDto> Procesos { get; set; } = new();
    }

    public class ProcesoDto
    {
        public int IdProceso { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public List<SubprocesoDto> Subprocesos { get; set; } = new();
    }

    public class SubprocesoDto
    {
        public int IdSubproceso { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public List<CasoUsoDto> CasosUso { get; set; } = new();
    }

    public class CasoUsoDto
    {
        public int IdCasoUso { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? ActorPrincipal { get; set; }
        public short? TipoCasoUso { get; set; }
        public string? Precondiciones { get; set; }
        public string? Postcondiciones { get; set; }
        public string? CriteriosDeAceptacion { get; set; }
    }

    // DTOs para la respuesta de IA
    public class AnalisisIADto
    {
        public List<ProcesoIADto> Procesos { get; set; } = new();
    }

    public class ProcesoIADto
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public List<SubprocesoIADto>? Subprocesos { get; set; }
    }

    public class SubprocesoIADto
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public List<CasoUsoIADto>? CasosUso { get; set; }
    }

    public class CasoUsoIADto
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? ActorPrincipal { get; set; }
        public short? TipoCasoUso { get; set; }
        public string? Precondiciones { get; set; }
        public string? Postcondiciones { get; set; }
        public string? CriteriosDeAceptacion { get; set; }
    }
}

