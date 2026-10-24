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

            if (EhSequenciaHomogenea(numeroLimpo))
                throw new ArgumentException("CNPJ válido não pode ser uma sequência homogênea.", nameof(numeroLimpo));

            if(!EhCnpjValido(numeroLimpo))
                throw new ArgumentException("CNPJ inválido: falha na validação matemática.", nameof(numeroLimpo));

            Numero = numeroLimpo;
        }


        private static bool EhSequenciaHomogenea(string numero)
        {
            return numero.Distinct().Count() == 1;

        }

        // Algoritmo oficial da Receita Federal (Módulo 11)
        private static bool EhCnpjValido(string numero)
        {
            int[] multiplicador1 = new int[12] { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplicador2 = new int[13] { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            string tempCnpj = numero.Substring(0, 12);
            int soma = 0;

            // Calcula o primeiro dígito verificador
            for (int i = 0; i < 12; i++)
                soma += int.Parse(tempCnpj[i].ToString()) * multiplicador1[i];

            int resto = (soma % 11);
            int digito = (resto < 2) ? 0 : 11 - resto;

            tempCnpj += digito;
            soma = 0;

            // Calcula o segundo dígito verificador
            for (int i = 0; i < 13; i++)
                soma += int.Parse(tempCnpj[i].ToString()) * multiplicador2[i];

            resto = (soma % 11);
            digito = (resto < 2) ? 0 : 11 - resto;

            // Compara o dígito calculado com o último dígito do CNPJ original
            return numero.EndsWith(digito.ToString());
        }
    }
}