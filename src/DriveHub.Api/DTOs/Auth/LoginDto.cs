using System.ComponentModel.DataAnnotations;

namespace DriveHub.Api.DTOs.Auth
{
    public class LoginDto
    {
        [Required(ErrorMessage = "O usuário é obrigatório.")]//Nome de Usuario ou E-mail
        public string Usuario { get; set; }

        [Required(ErrorMessage = "A senha é obrigatória.")]
        public string Senha { get; set; }
    }
}
