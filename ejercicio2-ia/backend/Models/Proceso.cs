namespace Backend.Models
{
    public class Proceso
    {
        public int IdProceso { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public List<Subproceso> Subprocesos { get; set; } = new();
    }
}
