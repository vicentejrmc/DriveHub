using DriveHub.Api.Domain.Common;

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
    }
}