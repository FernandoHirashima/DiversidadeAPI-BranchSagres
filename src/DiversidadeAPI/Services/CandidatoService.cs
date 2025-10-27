using AutoMapper;
using DiversidadeAPI.Data;
using DiversidadeAPI.DTOs;
using DiversidadeAPI.Interfaces;
using DiversidadeAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DiversidadeAPI.Services
{
    public class CandidatoService : ICandidatoService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CandidatoService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Candidato> CriarCandidatoAsync(CreateCandidatoDTO dto)
        {
            var candidato = new Candidato
            {
                Nome = dto.Nome,
                Genero = dto.Genero,
                Etnia = dto.Etnia,
                Sexualidade = dto.Sexualidade,
                Geracao = dto.Geracao,
                PCD = dto.PCD,
                VagaId = dto.VagaId
            };

            _context.Candidatos.Add(candidato);
            await _context.SaveChangesAsync();
            return candidato;
        }

        public async Task<List<CandidatoDTO>> GetCandidatosAsync()
        {
            var candidatos = await _context.Candidatos.ToListAsync();
            return _mapper.Map<List<CandidatoDTO>>(candidatos);
        }

        public async Task<List<CandidatoMatchDTO>> GetMatchesParaVagaAsync(int vagaId)
        {
            var vaga = await _context.Vagas.FindAsync(vagaId);
            if (vaga == null) return new List<CandidatoMatchDTO>();

            var candidatos = await _context.Candidatos.ToListAsync();

            var matches = candidatos.Select(c =>
            {
                double pontos = 0;
                double total = 5;

                if (c.Genero == vaga.GeneroDesejado) pontos++;
                if (c.Etnia == vaga.EtniaDesejada) pontos++;
                if (c.Sexualidade == vaga.SexualidadeDesejada) pontos++;
                if (c.Geracao == vaga.GeracaoDesejada) pontos++;
                if (c.PCD == vaga.PCDDesejado) pontos++;

                return new CandidatoMatchDTO
                {
                    Candidato = _mapper.Map<CandidatoDTO>(c),
                    PercentualCompatibilidade = Math.Round((pontos / total) * 100, 2)
                };
            }).OrderByDescending(m => m.PercentualCompatibilidade).ToList();

            return matches;
        }
    }
}
