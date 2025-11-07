using Backend.DTOs;

namespace Backend.Services
{
    public interface IAnalisisService
    {
        Task<AnalisisResponseDto> AnalizarRequerimientosAsync(string especificacion);
    }
}

