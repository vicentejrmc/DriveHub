using DriveHub.Api.Domain.ValueObjects;
using FluentAssertions;

namespace DriveHub.Api.Tests.UnitTests
{
    public class SenhaTests
    {
        // 1. Teste do fluxo feliz (Cenário principal)
        [Fact]
        public void CriarSenha_Valida_DeveGerarHash_DiferenteDoTextoPuro()
        {
            var textoPuro = "MinhaSenha123";

            var senha = new Senha(textoPuro);

            senha.Hash.Should().NotBeNullOrEmpty();
            senha.Hash.Should().NotBe(textoPuro);

        }

        // 2. Teste de exceção para senha vazia
        [Fact]
        public void CriarSenha_Vazia_DeveLancarExcecao()
        {
            var senhaVazia = "";

            Action act = () => new Senha(senhaVazia);

            act.Should().Throw<ArgumentException>()
                .WithMessage("*A senha não pode ser vazia.*");
        }

        // 3. Teste de exceção para senha com menos de 8 caracteres
        [Fact]
        public void CriarSenha_MenorDe8Caracteres_DeveLancarExcecao()
        {
            var senhaCurta = "1234567";

            Action act = () => new Senha(senhaCurta);

            act.Should().Throw<ArgumentException>()
                .WithMessage("*A senha deve ter pelo menos 8 caracteres.*"); 
        }

        // 4. Teste de verificação de senha
        [Fact]
        public void VerificarSenha_TextoCorreto_DeveRetornarTrue()
        {
            var textoPuro = "MinhaSenha123";

            var senha = new Senha(textoPuro);

            var resultado = senha.VerificarSenha(textoPuro);

            resultado.Should().BeTrue();
        }

        // 5. Teste de verificação de senha com texto incorreto
        [Fact]
        public void VerificarSenha_TextoIncorretoOuCaseSensitive_DeveRetornarFalse()
        {
            var textoPuroCorreto = "MinhaSenha123";
            var textoIncorreto = "minhasenha123";

            var senha = new Senha(textoPuroCorreto);

            var resultado = senha.VerificarSenha(textoIncorreto);

            resultado.Should().BeFalse();
        }
    }
}
