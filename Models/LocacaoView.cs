namespace DriveNow.MVC.Models
{
    public class LocacaoView
    {
        public int Id { get; set; }
        public DateOnly DataRetirada { get; set; }
        public DateOnly DataDevolucao { get; set; }
        public double ValorTotal { get; set; }
        public int ClienteId { get; set; }
        public string? NomeCliente { get; set; }
        public int VeiculoId { get; set; }
        public string? NomeVeiculo { get; set; }
    }
    public class ClienteView
    {
        public int Id { get; set; }
        public string Nome { get; set; }
    }
    public class VeiculoView
    {
        public int Id { get; set; }
        public string Modelo { get; set; }
    }
}
