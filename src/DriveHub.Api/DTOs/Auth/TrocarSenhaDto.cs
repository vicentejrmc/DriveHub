using System.ComponentModel.DataAnnotations;

namespace DriveHub.Api.DTOs.Auth
{
    public class TrocarSenhaDto
    {
        [Required(ErrorMessage = "A senha atual é obrigatória.")]
        public string SenhaAtual { get; set; }

        [Required(ErrorMessage = "A nova senha é obrigatória.")]
        [MinLength(8, ErrorMessage = "A nova senha deve ter no mínimo 8 caracteres.")]
        public string NovaSenha { get; set; }
    }
}
