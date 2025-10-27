using DiversidadeAPI.DTOs;
using DiversidadeAPI.Models;

public interface IVagaService
{
    Task<Vaga> CriarVagaAsync(CreateVagaDTO dto);
    Task<List<VagaDTO>> GetVagasAsync();
}
