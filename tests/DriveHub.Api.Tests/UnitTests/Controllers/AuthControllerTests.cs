using DriveHub.Api.Controllers;
using DriveHub.Api.DTOs.Auth;
using DriveHub.Api.Services.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DriveHub.Api.Tests.UnitTests.Controllers
{
    public class AuthControllerTests
    {
        // Teste 1: Registrar com dados inválidos (O Service lança ArgumentException)
        [Fact]
        public async Task RegistrarDadosInvalidos_DeveRetornar_400BadRequest()
        {
            var mockAuthService = new Mock<IAuthService>();

            // Simula que o Service validou e achou erro (ex: CNPJ inválido)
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

        // Teste 2: Login com falha (Senha errada ou Usuário inexistente)
        // O Service lança UnauthorizedAccessException para ambos os casos
        [Fact]
        public async Task Login_FalhaAutenticacao_DeveRetornar_401Unauthorized()
        {
            var mockAuthService = new Mock<IAuthService>();

            // Simula que o Service não achou o usuário ou a senha bateu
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

        // Teste 3: Login com Sucesso
        [Fact]
        public async Task Login_CredenciaisValidas_DeveRetornar200OkComToken()
        {
            var mockAuthService = new Mock<IAuthService>();
            var responseEsperada = new AuthResponseDto
            {
                Token = "token-falso-teste",
                NomeUsuario = "admin_teste",
                Perfil = "Administrador"
            };

            // Simula que o Service retornou o DTO com sucesso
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
    }
}