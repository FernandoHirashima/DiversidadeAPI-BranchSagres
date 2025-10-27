using DiversidadeAPI.DTOs;
using System.ComponentModel.DataAnnotations;

public class CreateTreinamentoDTO
{
    [Required, StringLength(120, MinimumLength = 1)]
    [RegularExpression(@"^[\wÀ-ÖØ-öø-ÿ\s\.\-]+$")]
    public string Nome { get; set; }
}

public class TreinamentoAdesaoDTO
{
    public string Nome { get; set; }
    public double PercentualAdesao { get; set; }
}

public class TreinamentoDetalhadoDTO
{
    public string Nome { get; set; }
    public List<ColaboradorDTO> Fez { get; set; }
    public List<ColaboradorDTO> NaoFez { get; set; }
}