using System.ComponentModel.DataAnnotations;

namespace DiversidadeAPI.DTOs
{
    public class CreateColaboradorDTO
    {
        [Required, StringLength(100, MinimumLength = 1)]
        [RegularExpression(@"^[A-Za-zÀ-ÖØ-öø-ÿ\s]+$")]
        public string Nome { get; set; }

        [Range(0, 3)]
        public int Genero { get; set; }

        [Range(0, 5)]
        public int Etnia { get; set; }

        [Range(0, 1)]
        public int Sexualidade { get; set; }

        [Range(0, 4)]
        public int Geracao { get; set; }

        public bool PCD { get; set; }
    }

    public class ColaboradorDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Genero { get; set; }
        public string Etnia { get; set; }
        public string Sexualidade { get; set; }
        public string Geracao { get; set; }
        public bool PCD { get; set; }
    }
}