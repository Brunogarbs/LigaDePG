using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LigaDePG.Models
{
    [Table("Usuarios")]
    public class Usuario
    {
        [Key]
        [Column("Id_Usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [Column("Usuario")]
        [StringLength(100)]
        public string NomeUsuario { get; set; } = string.Empty;

        [Required]
        [Column("Senha")]
        public string Senha { get; set; } = string.Empty;
    }
}