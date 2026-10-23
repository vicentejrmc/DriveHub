using DriveHub.Api.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace DriveHub.Api.Tests.UnitTests
{
    public class EmailTests
    {
        [Fact]
        public void CriarEmailValido_Deve_NormalizarParaMinusculas()
        {
            var enderecoOriginal = "UsuarioTeste@DRIVEhub.com";
            var endercoEsperado = "usuarioteste@drivehub.com";

            var email = new Email(enderecoOriginal);

            email.Endereco.Should().Be(endercoEsperado);
        }

        [Fact]
        public void CriarEmailVazio_DeveLancarExcecao()
        {
            var enderecoVazio = "";

            Action act = () => new Email(enderecoVazio);

            act.Should().Throw<ArgumentException>()
                .WithMessage("*O e-mail não pode ser vazio.*");
        }

        [Fact]
        public void CriarEmailInvalido_DeveLancarExcecao()
        {
            var enderecoInvalido = "usuario@invalido";

            Action act = () => new Email(enderecoInvalido);

            act.Should().Throw<ArgumentException>()
                .WithMessage("*O formato do e-mail é inválido.*");
        }
    }
}
