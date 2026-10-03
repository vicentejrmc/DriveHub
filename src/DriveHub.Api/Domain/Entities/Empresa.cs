using DriveHub.Api.Domain.Common;
using DriveHub.Api.Domain.ValueObjects;

namespace DriveHub.Api.Domain.Entities
{
    public class Empresa : EntityBase
    {
        public string Nome { get; private set; }
        public Cnpj Cnpj { get; private set; }
        public ICollection<Usuario> Usuarios { get; private set; } = new List<Usuario>();

        private Empresa(){ }

        public Empresa(string nome, Cnpj cnpj)
        {
            Nome = nome;
            Cnpj = cnpj;
        }

    }
}
