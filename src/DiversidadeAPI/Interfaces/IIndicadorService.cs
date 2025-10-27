using DiversidadeAPI.DTOs;

namespace DiversidadeAPI.Services.Interfaces
{
    public interface IIndicadorService
    {
        Task<IEnumerable<IndicadorDTO>> ObterIndicadoresAsync();
    }
}
