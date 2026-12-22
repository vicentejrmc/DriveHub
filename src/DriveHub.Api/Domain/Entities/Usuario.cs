using DriveHub.Api.Common;
using DriveHub.Api.Domain.Enums;
using DriveHub.Api.Domain.ValueObjects;

namespace DriveHub.Api.Domain.Entities
{
    public class Usuario : EntityBase
    {
        public Guid EmpresaId { get; private set; }
        public string NomeUsuario { get;private set; }
        public Email Email { get; private set; }
        public Senha Senha { get; private set; }
        public PerfilUsuario Perfil { get; private set; }
        public bool Ativo { get; private set; }
        public bool PrimeiroAcesso { get; private set; } = true;
        public Guid? FuncionarioId { get; private set; }

        private Usuario() { }

        public Usuario(
            Guid empresaId, 
            string nomeUsuario, 
            Email email, Senha senhaHash, 
            PerfilUsuario perfil, 
            bool primeiroAcesso = true
        )
        {
            EmpresaId = empresaId;
            NomeUsuario = nomeUsuario;
            Email = email;
            Senha = senhaHash;
            Perfil = perfil;
            Ativo = true;
            PrimeiroAcesso = primeiroAcesso;
        }

        public void VincularFuncionario(Guid funcionarioId) => FuncionarioId = funcionarioId;
        public void MarcarPrimeiroAcessoConcluido() => PrimeiroAcesso = false;

        public void AtualizarSenha(Senha novaSenha)
        {
            Senha = novaSenha;
        }
    }
}
