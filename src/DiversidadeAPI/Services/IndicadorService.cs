using DiversidadeAPI.Data;
using DiversidadeAPI.DTOs;
using DiversidadeAPI.Models;
using DiversidadeAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DiversidadeAPI.Services
{
    public class IndicadorService : IIndicadorService
    {
        private readonly AppDbContext _context;

        public IndicadorService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<IndicadorDTO>> ObterIndicadoresAsync()
        {
            var total = await _context.Colaboradores.CountAsync();
            if (total == 0) return new List<IndicadorDTO>();

            var indicadores = new List<IndicadorDTO>();

            indicadores.AddRange(await AgruparPorEnumAsync("Gênero", _context.Colaboradores.GroupBy(c => c.Genero)));
            indicadores.AddRange(await AgruparPorEnumAsync("Etnia", _context.Colaboradores.GroupBy(c => c.Etnia)));
            indicadores.AddRange(await AgruparPorEnumAsync("Sexualidade", _context.Colaboradores.GroupBy(c => c.Sexualidade)));
            indicadores.AddRange(await AgruparPorEnumAsync("Geração", _context.Colaboradores.GroupBy(c => c.Geracao)));
            indicadores.AddRange(await AgruparPorBoolAsync("PCD", _context.Colaboradores.GroupBy(c => c.PCD)));

            return indicadores;
        }

        private async Task<List<IndicadorDTO>> AgruparPorEnumAsync<T>(string categoria, IQueryable<IGrouping<T, Colaborador>> grupos)
        {
            var total = await _context.Colaboradores.CountAsync();
            var lista = new List<IndicadorDTO>();

            await foreach (var grupo in grupos.AsAsyncEnumerable())
            {
                lista.Add(new IndicadorDTO
                {
                    Categoria = categoria,
                    Grupo = grupo.Key.ToString(),
                    Percentual = Math.Round((double)grupo.Count() * 100 / total, 2)
                });
            }

            return lista;
        }

        private async Task<List<IndicadorDTO>> AgruparPorBoolAsync(string categoria, IQueryable<IGrouping<bool, Colaborador>> grupos)
        {
            var total = await _context.Colaboradores.CountAsync();
            var lista = new List<IndicadorDTO>();

            await foreach (var grupo in grupos.AsAsyncEnumerable())
            {
                lista.Add(new IndicadorDTO
                {
                    Categoria = categoria,
                    Grupo = grupo.Key ? "Sim" : "Não",
                    Percentual = Math.Round((double)grupo.Count() * 100 / total, 2)
                });
            }

            return lista;
        }
    }
}
