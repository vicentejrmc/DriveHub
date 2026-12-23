namespace DriveHub.Api.DTOs.Funcionario
{
    public class FuncionarioResponseDto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public DateTime DataAdmissao { get; set; }
        public decimal Salario { get; set; }
        public bool Ativo { get; set; }
    }
}
