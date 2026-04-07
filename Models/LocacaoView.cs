namespace DriveNow.MVC.Models
{
    public class LocacaoView
    {
        public DateOnly DataRetirada { get; set; }
        public DateOnly DataDevolucao { get; set; }
        public double ValorTotal { get; set; }
        public string NomeCliente { get; set; }
        public string NomeVeiculo { get; set; }
    }
}
