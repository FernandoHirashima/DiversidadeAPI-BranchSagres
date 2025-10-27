using System.ComponentModel.DataAnnotations;

namespace DiversidadeAPI.Models
{
    public class Candidato
    {
        public int Id { get; set; }

        [Required, StringLength(100, MinimumLength = 1)]
        [RegularExpression(@"^[A-Za-zÀ-ÖØ-öø-ÿ\s]+$",
            ErrorMessage = "Nome deve conter apenas letras e espaços.")]
        public string Nome { get; set; }

        [Range(0, 3)] public Genero Genero { get; set; }
        [Range(0, 5)] public Etnia Etnia { get; set; }
        [Range(0, 1)] public Sexualidade Sexualidade { get; set; }
        [Range(0, 4)] public Geracao Geracao { get; set; }

        public bool PCD { get; set; } = false;

        [Required] public int VagaId { get; set; }
        public Vaga Vaga { get; set; }
    }
}
