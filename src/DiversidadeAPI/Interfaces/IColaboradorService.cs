using DiversidadeAPI.DTOs;
using DiversidadeAPI.Models;

namespace DiversidadeAPI.Interfaces
{
    public interface IColaboradorService
    {
        Task<Colaborador> CriarColaborador(CreateColaboradorDTO dto);
        Task<List<ColaboradorDTO>> GetColaboradoresAsync(int page, int pageSize);
    }
}
