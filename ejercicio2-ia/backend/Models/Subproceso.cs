namespace Backend.Models
{
    public class Subproceso
    {
        public int IdSubproceso { get; set; }
        public int IdProceso { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public Proceso Proceso { get; set; } = null!;
        public List<CasoUso> CasosUso { get; set; } = new();
    }
}
