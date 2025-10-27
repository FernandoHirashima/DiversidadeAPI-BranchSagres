using DiversidadeAPI.DTOs;
using DiversidadeAPI.Models;

namespace DiversidadeAPI.Interfaces
{
    public interface ICandidatoService
    {
        Task<Candidato> CriarCandidatoAsync(CreateCandidatoDTO dto);
        Task<List<CandidatoDTO>> GetCandidatosAsync();
        Task<List<CandidatoMatchDTO>> GetMatchesParaVagaAsync(int vagaId);
    }

}
