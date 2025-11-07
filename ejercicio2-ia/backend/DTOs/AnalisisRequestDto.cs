using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs
{
    public class AnalisisRequestDto
    {
        [Required(ErrorMessage = "La especificación es requerida")]
        [MinLength(10, ErrorMessage = "La especificación debe tener al menos 10 caracteres")]
        public string Especificacion { get; set; } = string.Empty;
    }
}

