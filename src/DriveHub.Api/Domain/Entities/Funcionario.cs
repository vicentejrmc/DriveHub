using DriveHub.Api.Common;

namespace DriveHub.Api.Domain.Entities
{
    public class Funcionario : EntityBase    {
        public string Nome { get; private set; }
        public DateTime DataAdmissao { get; private set; }
        public decimal Salario { get; private set; }
        public bool Ativo { get; private set; } = true;
        public Guid EmpresaId { get; private set; }
        public Guid UsuarioId { get; private set; }

        public Usuario Usuario { get; private set; }

        private Funcionario() { }

        public Funcionario(string nome, DateTime dataAdmissao, decimal salario, Guid empresaId, Guid usuarioId)
        {
            Nome = nome;
            DataAdmissao = dataAdmissao;
            Salario = salario;
            EmpresaId = empresaId;
            UsuarioId = usuarioId;
        }

        public void Ativar() => Ativo = true;
        public void Desativar() => Ativo = false;

        public void AtualizarNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome não pode ser vazio.");

            Nome = nome;
        }

        public void AtualizarDados(string nome, decimal salario)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome não pode ser vazio.");

            if (salario < 0)
                throw new ArithmeticException("O salário não pode ser negativo.");

            Nome = nome;
            Salario = salario;
        }

    }
}