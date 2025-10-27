namespace DiversidadeAPI.Models
{
    public class ColaboradorTreinamento
    {
        public int ColaboradorId { get; set; }
        public Colaborador Colaborador { get; set; }

        public int TreinamentoId { get; set; }
        public Treinamento Treinamento { get; set; }
    }
}
