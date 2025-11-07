using Backend.DTOs;

namespace Backend.Interfaces
{
    public interface IOpenRouterService
    {
        Task<AnalisisIADto> AnalizarConIAAsync(string especificacion);
    }
}

