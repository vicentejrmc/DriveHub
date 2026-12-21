using System.Reflection.Metadata.Ecma335;

namespace DriveHub.Api.DTOs.Funcionario
{
    public class FuncionarioCadastradoResponseDto
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public string NomeUsuario { get; set; }
        public string SenhaTemporaria { get; set; }
        public DateTime DataAdmissao { get; set; }
        public decimal Salario { get; set; }
    }
}