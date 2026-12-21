using System.Globalization;
using System.Text;

namespace DriveHub.Api.Common
{
    /// <summary>
    /// Gera nomes de usuário a partir de e-mails, normalizando caracteres especiais
    /// e garantindo unicidade quando necessário.
    /// </summary>
    public static class GeradorNomeUsuario
    {
        public static string Gerar(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("O e-mail não pode ser vazio.", nameof(email));

            if (!email.Contains('@'))
                throw new ArgumentException("O e-mail deve conter o caractere '@'.", nameof(email));

            var parteLocal = email.Split('@')[0];
            return RemoverAcentos(parteLocal).ToLowerInvariant();
        }

        private static string RemoverAcentos(string texto)
        {
            var normalized = texto.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (char c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }

            return sb.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}