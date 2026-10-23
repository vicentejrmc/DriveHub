using DriveHub.Api.Domain.ValueObjects;
using FluentAssertions;

namespace DriveHub.Api.Tests.UnitTests
{
    public class CnpjTests
    {
        [Fact]
        public void Criar_CnpjValido_Deve_NormalizarParaApenasNumeros()
        {
            var cnpjOriginal = "12.345.678/0001-95";
            var cnpjEsperado = "12345678000195";

            var cnpj = new Cnpj(cnpjOriginal);

            cnpj.Numero.Should().Be(cnpjEsperado);
        }

        [Fact]
        public void Criar_CnpjVazioOuNulo_DeveLancarExcecao()
        {
            var cnpjVazio = "";

            Action act = () => new Cnpj(cnpjVazio);

            act.Should().Throw<ArgumentException>()
                .WithMessage("*CNPJ não pode ser nulo ou vazio.*");
        }

        [Fact]
        public void CriarCnpj_ComMenosDe14Digitos_DeveLancarExcecao()
        {
            var cnpjCurto = "12.345.678/0001-9";

            Action act = () => new Cnpj(cnpjCurto);

            act.Should().Throw<ArgumentException>()
                .WithMessage("*CNPJ deve ter 14 dígitos.*");
        }
    }
}
