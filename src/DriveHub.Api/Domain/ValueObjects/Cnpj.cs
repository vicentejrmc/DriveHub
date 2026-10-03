using System.Text.RegularExpressions;

namespace DriveHub.Api.Domain.ValueObjects
{
    public class Cnpj
    {
        public string Numero { get; private set; }

        private Cnpj() { }

        public Cnpj(string numero)
        {
            if (string.IsNullOrWhiteSpace(numero))
                throw new ArgumentException("CNPJ não pode ser nulo ou vazio.", nameof(numero));

            string numeroLimpo = Regex.Replace(numero, @"\D", "");

            if (numeroLimpo.Length != 14)
                throw new ArgumentException("CNPJ deve ter 14 dígitos.", nameof(numero));

            Numero = numeroLimpo;
        }
    }
}
