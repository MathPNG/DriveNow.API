using System.ComponentModel.DataAnnotations;

namespace DriveNow.API.Models
{
    public class Locacao
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        public int VeiculoId { get; set; }
        public Veiculo? Veiculo { get; set; }

        [Required]
        public DateTime DataRetirada { get; set; }

        [Required]
        public DateTime DataDevolucao { get; set; }

        public decimal ValorTotal { get; set; }
    }
}