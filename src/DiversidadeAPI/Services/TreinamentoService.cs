using DiversidadeAPI.Data;
using DiversidadeAPI.DTOs;
using DiversidadeAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DiversidadeAPI.Services
{
    public class TreinamentoService : ITreinamentoService
    {
        private readonly AppDbContext _context;

        public TreinamentoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Treinamento> CriarTreinamentoAsync(CreateTreinamentoDTO dto)
        {
            var treinamento = new Treinamento { Nome = dto.Nome };
            _context.Treinamentos.Add(treinamento);
            await _context.SaveChangesAsync();
            return treinamento;
        }

        public async Task<List<TreinamentoAdesaoDTO>> GetTreinamentosAsync()
        {
            var totalColaboradores = await _context.Colaboradores.CountAsync();

            return await _context.Treinamentos
                .Select(t => new TreinamentoAdesaoDTO
                {
                    Nome = t.Nome,
                    PercentualAdesao = totalColaboradores == 0
                        ? 0
                        : t.Colaboradores.Count() * 100.0 / totalColaboradores
                }).ToListAsync();
        }

        public async Task<TreinamentoDetalhadoDTO> GetTreinamentoDetalhadoAsync(int id)
        {
            var treinamento = await _context.Treinamentos
                .Include(t => t.Colaboradores)
                    .ThenInclude(ct => ct.Colaborador)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (treinamento == null) return null;

            var todosColaboradores = await _context.Colaboradores.ToListAsync();
            var colaboradoresFez = treinamento.Colaboradores.Select(ct => ct.Colaborador).ToList();
            var colaboradoresNaoFez = todosColaboradores.Except(colaboradoresFez).ToList();

            return new TreinamentoDetalhadoDTO
            {
                Nome = treinamento.Nome,
                Fez = colaboradoresFez.Select(c => new ColaboradorDTO
                {
                    Id = c.Id,
                    Nome = c.Nome,
                    Genero = c.Genero.ToString(),
                    Etnia = c.Etnia.ToString(),
                    Sexualidade = c.Sexualidade.ToString(),
                    Geracao = c.Geracao.ToString(),
                    PCD = c.PCD
                }).ToList(),
                NaoFez = colaboradoresNaoFez.Select(c => new ColaboradorDTO
                {
                    Id = c.Id,
                    Nome = c.Nome,
                    Genero = c.Genero.ToString(),
                    Etnia = c.Etnia.ToString(),
                    Sexualidade = c.Sexualidade.ToString(),
                    Geracao = c.Geracao.ToString(),
                    PCD = c.PCD
                }).ToList()
            };
        }

        public async Task AtribuirTreinamentoAsync(int colaboradorId, int treinamentoId)
        {
            var existe = await _context.ColaboradorTreinamentos
                .AnyAsync(ct => ct.ColaboradorId == colaboradorId && ct.TreinamentoId == treinamentoId);

            if (!existe)
            {
                _context.ColaboradorTreinamentos.Add(new ColaboradorTreinamento
                {
                    ColaboradorId = colaboradorId,
                    TreinamentoId = treinamentoId
                });

                await _context.SaveChangesAsync();
            }
        }
    }
}
