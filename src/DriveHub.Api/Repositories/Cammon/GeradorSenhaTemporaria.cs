using System.Security.Cryptography;

namespace DriveHub.Api.Repositories.Cammon
{
    public static class GeradorSenhaTemporaria
    {
        private static readonly string Caracteres =
            "abcdefghijklmnopqrstuvwxyz" +
            "ABCDEFGHIJKLMNOPQRSTUVWXYZ" +
            "0123456789" +
            "!@#$%^&*";

        public static string Gerar(int tamanho = 12)
        {
            var senha = new char[tamanho];
            for ( int i = 0; i < tamanho; i++)
            {
                senha[i] = Caracteres[RandomNumberGenerator.GetInt32(Caracteres.Length)];
            }

            return new string(senha);
        }
    }
}
