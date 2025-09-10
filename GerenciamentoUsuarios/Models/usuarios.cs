using System.ComponentModel.DataAnnotations;

namespace GerenciamentoUsuarios.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; }

        [Required]
        public string Email { get; set; }

        public DateTime UltimoAcesso { get; set; }
    }

}