using DriveHub.Api.Controllers;
using DriveHub.Api.DTOs.Auth;
using DriveHub.Api.Services.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;

namespace DriveHub.Api.Tests.UnitTests.Controllers
{
    public class AuthControllerTests
    {
        // ==========================================
        // TESTES DE REGISTRO
        // ==========================================
        [Fact]
        public async Task RegistrarDadosInvalidos_DeveRetornar_400BadRequest()
        {
            var mockAuthService = new Mock<IAuthService>();
            mockAuthService
                .Setup(s => s.RegistrarAsync(It.IsAny<RegistrarEmpresaDto>()))
                .ThrowsAsync(new ArgumentException("CNPJ inválido"));

            var controller = new AuthController(mockAuthService.Object);
            var dtoInvalido = new RegistrarEmpresaDto { /* dados qualquer */ };

            var result = await controller.Registrar(dtoInvalido);

            result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result as BadRequestObjectResult;
            badRequestResult.StatusCode.Should().Be(400);
        }

        // ==========================================
        // TESTES DE LOGIN
        // ==========================================
        [Fact]
        public async Task Login_FalhaAutenticacao_DeveRetornar_401Unauthorized()
        {
            var mockAuthService = new Mock<IAuthService>();
            mockAuthService
                .Setup(s => s.LoginAsync(It.IsAny<LoginDto>()))
                .ThrowsAsync(new UnauthorizedAccessException("Usuário ou senha inválidos."));

            var controller = new AuthController(mockAuthService.Object);
            var loginDto = new LoginDto { Usuario = "erro", Senha = "erro" };

            var result = await controller.Login(loginDto);

            result.Should().BeOfType<UnauthorizedObjectResult>();
            var unauthorizedResult = result as UnauthorizedObjectResult;
            unauthorizedResult.StatusCode.Should().Be(401);
        }

        [Fact]
        public async Task Login_CredenciaisValidas_DeveRetornar200OkComToken()
        {
            var mockAuthService = new Mock<IAuthService>();
            var responseEsperada = new AuthResponseDto
            {
                Token = "token-falso-teste",
                NomeUsuario = "admin_teste",
                Perfil = "Administrador",
                PrimeiroAcesso = false  // ← ADICIONADO
            };

            mockAuthService
                .Setup(s => s.LoginAsync(It.IsAny<LoginDto>()))
                .ReturnsAsync(responseEsperada);

            var controller = new AuthController(mockAuthService.Object);
            var loginDto = new LoginDto { Usuario = "admin", Senha = "123" };

            var result = await controller.Login(loginDto);

            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult.StatusCode.Should().Be(200);
            okResult.Value.Should().BeEquivalentTo(responseEsperada);
        }

        // ==========================================
        // TESTES DE LOGOUT
        // ==========================================
        [Fact]
        public void Logout_DeveRetornar200Ok()
        {
            var mockAuthService = new Mock<IAuthService>();
            var controller = new AuthController(mockAuthService.Object);

            var result = controller.Logout();

            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult.StatusCode.Should().Be(200);
        }

        // ==========================================
        // TESTES DE TROCAR SENHA (NOVOS)
        // ==========================================

        // Helper para simular o Usuário Logado no Controller
        private void SimularUsuarioLogado(AuthController controller, string usuarioId)
        {
            var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, usuarioId) };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
            };
        }

        [Fact]
        public async Task TrocarSenha_Sucesso_DeveRetornar200Ok()
        {
            var mockAuthService = new Mock<IAuthService>();
            var controller = new AuthController(mockAuthService.Object);

            // Simula que o Admin está logado
            SimularUsuarioLogado(controller, "12345678-1234-1234-1234-123456789012");

            var dto = new TrocarSenhaDto { SenhaAtual = "123", NovaSenha = "456" };

            var result = await controller.TrocarSenha(dto);

            result.Should().BeOfType<OkObjectResult>();
            mockAuthService.Verify(s => s.TrocarSenhaAsync(It.IsAny<Guid>(), dto), Times.Once);
        }

        [Fact]
        public async Task TrocarSenha_SemUsuarioLogado_DeveRetornar401()
        {
            var mockAuthService = new Mock<IAuthService>();
            var controller = new AuthController(mockAuthService.Object);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity())
                }
            };

            var dto = new TrocarSenhaDto { SenhaAtual = "12345678", NovaSenha = "23456789" };

            var result = await controller.TrocarSenha(dto);

            result.Should().BeOfType<UnauthorizedObjectResult>();
        }

        [Fact]
        public async Task TrocarSenha_SenhaAtualErrada_DeveRetornar401()
        {
            var mockAuthService = new Mock<IAuthService>();
            mockAuthService
                .Setup(s => s.TrocarSenhaAsync(It.IsAny<Guid>(), It.IsAny<TrocarSenhaDto>()))
                .ThrowsAsync(new UnauthorizedAccessException("A senha atual está incorreta."));

            var controller = new AuthController(mockAuthService.Object);
            SimularUsuarioLogado(controller, "12345678-1234-1234-1234-123456789012");

            var dto = new TrocarSenhaDto { SenhaAtual = "errada", NovaSenha = "nova" };

            var result = await controller.TrocarSenha(dto);

            result.Should().BeOfType<UnauthorizedObjectResult>();
        }

        [Fact]
        public async Task TrocarSenha_UsuarioNaoEncontrado_DeveRetornar400()
        {
            var mockAuthService = new Mock<IAuthService>();
            mockAuthService
                .Setup(s => s.TrocarSenhaAsync(It.IsAny<Guid>(), It.IsAny<TrocarSenhaDto>()))
                .ThrowsAsync(new ArgumentException("Usuário não encontrado."));

            var controller = new AuthController(mockAuthService.Object);
            SimularUsuarioLogado(controller, "12345678-1234-1234-1234-123456789012");

            var dto = new TrocarSenhaDto { SenhaAtual = "123", NovaSenha = "456" };

            var result = await controller.TrocarSenha(dto);

            result.Should().BeOfType<BadRequestObjectResult>();
        }
    }
}