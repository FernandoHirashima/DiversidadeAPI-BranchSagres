using DiversidadeAPI.Models;

public interface ITreinamentoService
{
    Task<Treinamento> CriarTreinamentoAsync(CreateTreinamentoDTO dto);
    Task<List<TreinamentoAdesaoDTO>> GetTreinamentosAsync();
    Task<TreinamentoDetalhadoDTO> GetTreinamentoDetalhadoAsync(int id);
    Task AtribuirTreinamentoAsync(int colaboradorId, int treinamentoId);
}
