using System.ComponentModel.DataAnnotations;

namespace DriveHub.Api.DTOs.Funcionario
{
    public class RegistrarFuncionarioDto
    {
        [Required(ErrorMessage = "O nome do funcionário é obrigatório.")]
        [MaxLength(100, ErrorMessage = "O nome do funcionário não pode exceder 100 caracteres.")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O e-mail do funcionário é obrigatório.")]
        [EmailAddress(ErrorMessage = "O e-mail do funcionário não é válido.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "A data de admissão do funcionário é obrigatória.")]
        public DateTime DataAdmissao { get; set; }

        [Required(ErrorMessage = "O salário do funcionário é obrigatório.")]
        [Range(0, double.MaxValue, ErrorMessage = "O salário não pode ser negativo.")]
        public decimal Salario { get; set; }
    }
}
