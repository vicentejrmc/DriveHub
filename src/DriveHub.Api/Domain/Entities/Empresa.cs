using DriveHub.Api.Domain.Common;

namespace DriveHub.Api.Domain.Entities
{
    public class Empresa : EntityBase
    {
        public string Nome { get; private set; }
        public string Cnpj { get; private set; }
        public ICollection<Usuario> Usuarios { get; private set; } = new List<Usuario>();

        private Empresa(){ }

        public Empresa(string nome, string cnpj)
        {
            Nome = nome;
            Cnpj = cnpj;
        }

    }
}
