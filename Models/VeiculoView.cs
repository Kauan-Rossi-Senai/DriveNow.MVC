using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DriveNow.MVC.Models
{
    public class VeiculoView
    {
        public int Id { get; set; }
        public string Modelo { get; set; }
        
        public string Placa { get; set; }
        
        public double ValorDiaria { get; set; }
        public int AgenciaId { get; set; }
        public Agencia? Agencia { get; set; }
        public string? FotoUrl { get; set; }
        public IFormFile FotoUpload { get; set; }
    }
    public class Agencia
    {
        public int Id { get; set; }
        public string NomeFantasia { get; set; }
    }
}
