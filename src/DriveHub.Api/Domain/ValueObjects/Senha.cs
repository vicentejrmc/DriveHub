namespace DriveHub.Api.Domain.ValueObjects
{
    public class Senha
    {
        public string Hash { get; private set; }

        private Senha() { }

        public Senha (string textoPuro)
        {
            if (string.IsNullOrWhiteSpace(textoPuro))
                throw new ArgumentException("A senha não pode ser vazia.", nameof(textoPuro));

            //(Padrão NIST)
            if (textoPuro.Length < 8)
                throw new ArgumentException("A senha deve ter pelo menos 8 caracteres.", nameof(textoPuro));

            Hash = BCrypt.Net.BCrypt.HashPassword(textoPuro);
        }

        public static Senha Restaurar(string hash)
        {
            return new Senha { Hash = hash };
        }

        public bool VerificarSenha(string textoPuro)
        {
            return BCrypt.Net.BCrypt.Verify(textoPuro, this.Hash);
        }
    }
}
