using AutoMapper;
using DiversidadeAPI.DTOs;
using DiversidadeAPI.Models;

namespace DiversidadeAPI.Profiles
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {

            CreateMap<CreateCandidatoDTO, Candidato>();
            CreateMap<Candidato, CandidatoDTO>();

            CreateMap<CreateColaboradorDTO, Colaborador>();
            CreateMap<Colaborador, ColaboradorDTO>();
        }
    }
}
