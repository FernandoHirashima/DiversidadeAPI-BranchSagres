using System.ComponentModel.DataAnnotations;
using DiversidadeAPI.Models;

namespace DiversidadeAPI.DTOs
{
    public class VagaDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public bool VagaDeDiversidade { get; set; }

        public Genero? GeneroDesejado { get; set; }
        public Etnia? EtniaDesejada { get; set; }
        public Sexualidade? SexualidadeDesejada { get; set; }
        public bool? PCDDesejado { get; set; }
        public Geracao? GeracaoDesejada { get; set; }
    }

    public class CreateVagaDTO : IValidatableObject
    {
        [Required, StringLength(120, MinimumLength = 1)]
        [RegularExpression(@"^[\wÀ-ÖØ-öø-ÿ\s\.\-]+$")]
        public string Nome { get; set; }

        public bool VagaDeDiversidade { get; set; }

        [Range(0, 3)]
        public Genero? GeneroDesejado { get; set; }

        [Range(0, 5)]
        public Etnia? EtniaDesejada { get; set; }

        [Range(0, 1)]
        public Sexualidade? SexualidadeDesejada { get; set; }

        [Range(0, 4)]
        public Geracao? GeracaoDesejada { get; set; }

        public bool? PCDDesejado { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (VagaDeDiversidade)
            {
                var camposNulos = new (string Nome, object? Valor)[]
                {
                    (nameof(GeneroDesejado), GeneroDesejado),
                    (nameof(EtniaDesejada), EtniaDesejada),
                    (nameof(SexualidadeDesejada), SexualidadeDesejada),
                    (nameof(GeracaoDesejada), GeracaoDesejada),
                    (nameof(PCDDesejado), PCDDesejado)
                }.Where(c => c.Valor == null).Select(c => c.Nome);

                if (camposNulos.Any())
                {
                    yield return new ValidationResult(
                        $"Os campos [{string.Join(", ", camposNulos)}] são obrigatórios quando VagaDeDiversidade = true.",
                        camposNulos);
                }
            }
        }
    }
}
