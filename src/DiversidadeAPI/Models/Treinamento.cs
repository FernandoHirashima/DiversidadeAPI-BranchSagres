using System.ComponentModel.DataAnnotations;

namespace DiversidadeAPI.Models
{
    public class Treinamento
    {
        public int Id { get; set; }

        [Required, StringLength(120, MinimumLength = 1)]
        // Nome livre: letras, números, pontuação básica
        [RegularExpression(@"^[\wÀ-ÖØ-öø-ÿ\s\.\-]+$")]
        public string Nome { get; set; }

        public ICollection<ColaboradorTreinamento> Colaboradores { get; set; }
            = new List<ColaboradorTreinamento>();
    }
}
