using DriveNow.API.Models;
using System.ComponentModel.DataAnnotations;

public class Veiculo
{
    public int Id { get; set; }

    [Required]
    public string Modelo { get; set; } = string.Empty;

    [Required]
    public string Placa { get; set; } = string.Empty;

    [Required]
    public decimal ValorDiaria { get; set; }

    public int AgenciaId { get; set; }
    public Agencia Agencia { get; set; } = null!;
}