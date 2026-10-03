using System.Text.RegularExpressions;

namespace DriveHub.Api.Domain.ValueObjects
{
    public class Email
    {
        public string Endereco { get; private set; }

        private Email() { }

        public Email(string endereco)
        {
            if (string.IsNullOrWhiteSpace(endereco))
                throw new ArgumentException("O e-mail não pode ser vazio.", nameof(endereco));

            string padraoRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (!Regex.IsMatch(endereco, padraoRegex))
                throw new ArgumentException("O formato do e-mail é inválido.", nameof(endereco));

            Endereco = endereco.ToLowerInvariant().Trim();
        }
    }
}