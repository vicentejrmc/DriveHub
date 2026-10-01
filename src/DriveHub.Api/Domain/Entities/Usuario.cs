using DriveHub.Api.Domain.Common;
using DriveHub.Api.Domain.Enums;

namespace DriveHub.Api.Domain.Entities
{
    public class Usuario : EntityBase
    {
        public Guid EmpresaId { get; private set; }
        public string NomeUsuario { get;private set; }
        public string Email { get; private set; }
        public string SenhaHash { get; private set; }
        public PerfilUsuario Perfil { get; private set; }
        public bool Ativo { get; private set; }

        private Usuario() { }

        public Usuario(Guid empresaId, string nomeUsuario, string email, string senhaHash, PerfilUsuario perfil)
        {
            EmpresaId = empresaId;
            NomeUsuario = nomeUsuario;
            Email = email;
            SenhaHash = senhaHash;
            Perfil = perfil;
            Ativo = true;
        }
    }
}
