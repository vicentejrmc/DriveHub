using System.ComponentModel.DataAnnotations;

namespace DriveHub.Api.DTOs.Funcionario
{
    public class EditarFuncionarioDto
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [MaxLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; }

        public DateTime? DataAdmissao { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "O salário não pode ser negativo.")]
        public decimal? Salario { get; set; }
    }
}
