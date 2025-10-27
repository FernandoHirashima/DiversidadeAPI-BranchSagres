using DiversidadeAPI.Data;
using DiversidadeAPI.DTOs;
using DiversidadeAPI.Interfaces;
using DiversidadeAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DiversidadeAPI.Services
{
    public class ColaboradorService : IColaboradorService
    {
        private readonly AppDbContext _context;

        public async Task<Colaborador> CriarColaborador(CreateColaboradorDTO dto)
        {
            var colaborador = new Colaborador
            {
                Nome = dto.Nome,
                Genero = (Genero)dto.Genero,
                Etnia = (Etnia)dto.Etnia,
                Sexualidade = (Sexualidade)dto.Sexualidade,
                Geracao = (Geracao)dto.Geracao,
                PCD = dto.PCD
            };

            _context.Colaboradores.Add(colaborador);
            await _context.SaveChangesAsync();
            return colaborador;
        }

        public ColaboradorService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ColaboradorDTO>> GetColaboradoresAsync(int page, int pageSize)
        {
            return await _context.Colaboradores
                .AsNoTracking()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new ColaboradorDTO
                {
                    Id = c.Id,
                    Nome = c.Nome,
                    Genero = c.Genero.ToString(),
                    Etnia = c.Etnia.ToString(),
                    Sexualidade = c.Sexualidade.ToString(),
                    Geracao = c.Geracao.ToString(),
                    PCD = c.PCD
                })
                .ToListAsync();
        }
    }
}
