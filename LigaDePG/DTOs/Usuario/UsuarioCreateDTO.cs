using System.ComponentModel.DataAnnotations;

namespace LigaDePG.DTOs.Usuario
{
    public class UsuarioCreateDTO
    {
        [Required(ErrorMessage = "Informe o usuário.")]
        [Display(Name = "Usuário")]
        public string NomeUsuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a senha.")]
        [DataType(DataType.Password)]
        public string Senha { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme a senha.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmação de Senha")]
        public string Confirmacao { get; set; } = string.Empty;
    }
}