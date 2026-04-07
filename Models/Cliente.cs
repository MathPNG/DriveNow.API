using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DriveNow.API.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        [Required]
        public string Nome { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required, StringLength(11)]
        public string Cpf { get; set; }
    }
}
