using DiversidadeAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace DiversidadeAPI.DTOs
{
    public class CreateCandidatoDTO
    {
        [Required, StringLength(100, MinimumLength = 1)]
        [RegularExpression(@"^[A-Za-zÀ-ÖØ-öø-ÿ\s]+$", ErrorMessage = "Nome deve conter apenas letras e espaços.")]
        public string Nome { get; set; }

        [Range(0, 3)]
        public Genero Genero { get; set; }

        [Range(0, 5)]
        public Etnia Etnia { get; set; }

        [Range(0, 1)]
        public Sexualidade Sexualidade { get; set; }

        [Range(0, 4)]
        public Geracao Geracao { get; set; }

        public bool PCD { get; set; } = false;

        [Required]
        public int VagaId { get; set; }
    }

    public class CandidatoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public Genero Genero { get; set; }
        public Etnia Etnia { get; set; }
        public Sexualidade Sexualidade { get; set; }
        public Geracao Geracao { get; set; }
        public bool PCD { get; set; } = false;
    }

    public class CandidatoMatchDTO
    {
        public CandidatoDTO Candidato { get; set; }
        public double PercentualCompatibilidade { get; set; }
    }

}
