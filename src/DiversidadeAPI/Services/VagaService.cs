using DiversidadeAPI.Data;
using DiversidadeAPI.DTOs;
using DiversidadeAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DiversidadeAPI.Services
{
    public class VagaService : IVagaService
    {
        private readonly AppDbContext _context;

        public VagaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Vaga> CriarVagaAsync(CreateVagaDTO dto)
        {
            var vaga = new Vaga
            {
                Nome = dto.Nome,
                VagaDeDiversidade = dto.VagaDeDiversidade,
                GeneroDesejado = dto.GeneroDesejado,
                EtniaDesejada = dto.EtniaDesejada,
                SexualidadeDesejada = dto.SexualidadeDesejada,
                PCDDesejado = dto.PCDDesejado,
                GeracaoDesejada = dto.GeracaoDesejada
            };

            _context.Vagas.Add(vaga);
            await _context.SaveChangesAsync();
            return vaga;
        }

        public async Task<List<VagaDTO>> GetVagasAsync()
        {
            return await _context.Vagas
                .Select(v => new VagaDTO
                {
                    Id = v.Id,
                    Nome = v.Nome,
                    VagaDeDiversidade = v.VagaDeDiversidade,
                    GeneroDesejado = v.GeneroDesejado,
                    EtniaDesejada = v.EtniaDesejada,
                    SexualidadeDesejada = v.SexualidadeDesejada,
                    PCDDesejado = v.PCDDesejado,
                    GeracaoDesejada = v.GeracaoDesejada
                })
                .ToListAsync();
        }
    }
}
