using System.ComponentModel.DataAnnotations;

namespace DriveHub.Api.DTOs.Auth
{
    /// <summary>
    /// DTO para receber os dados do formulário de cadastro inicial.
    /// Ele protege o domínio recebendo apenas strings brutas, que serão 
    /// validadas e transformadas em Value Objects pela camada de aplicação.
    /// </summary>

    public class RegistrarEmpresaDto
    {
        [Required(ErrorMessage = "O nome da empresa é obrigatório.")]
        public string NomeEmpresa { get; set; }

        [Required(ErrorMessage = "O CNPJ da empresa é obrigatório.")]
        public string Cnpj { get; set; }

        [Required(ErrorMessage = "O nome do usuário é obrigatório.")]
        public string NomeUsuario { get; set; }

        [Required(ErrorMessage = "O e-mail do usuário é obrigatório.")]
        [EmailAddress(ErrorMessage = "O formato do e-mail é inválido")]
        public string Email { get; set; }
        
        [Required(ErrorMessage = "A senha do usuário é obrigatória.")]
        [MinLength(8, ErrorMessage = "A senha deve ter pelo menos 8 caracteres.")]
        public string Senha { get; set; }
    }
}
