using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Usuarios
{
    [Key]
    public int Id_Usuario { get; set; }

    [Required(ErrorMessage = "O nome de usuário é obrigatório.")]
    public string? Usuario{ get; set; }

    [Required(ErrorMessage = "A senha é obrigatória.")]
    [DataType(DataType.Password)]
    public string? Senha { get; set; }

    [Required(ErrorMessage = "A confirmação de senha é obrigatória.")]
    [DataType(DataType.Password)]
    [Compare("Senha", ErrorMessage = "As senhas não coincidem.")]
    [NotMapped]
    public string? Confirmacao{ get; set; }
}
