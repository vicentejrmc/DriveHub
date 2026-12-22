using DriveHub.Api.Controllers;
using DriveHub.Api.DTOs.Funcionario;
using DriveHub.Api.Services.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;

namespace DriveHub.Api.Tests.UnitTests.Controllers
{
    public class FuncionarioControllerTests
    {
        //Helper. Simula admim Logado
        private void SimularAdminLogado(FuncionarioController controller, string empresaId)
        {
            var claims = new List<Claim> { new Claim("EmpresaId", empresaId)};
            var identity = new ClaimsIdentity(claims, "TestAuth");
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity)}
            };
        }

        [Fact]
        public async Task Registrar_Sucesso_DeveRetornar201Created()
        {
            var mockService = new Mock<IFuncionarioService>();
            var responseEsperada = new FuncionarioRegistradoResponseDto
            {
                Nome = "João Silva",
                NomeUsuario = "joao.silva",
                SenhaTemporaria ="Senha123"
            };

            mockService
                .Setup(s => s.RegistrarAsync(It.IsAny<RegistrarFuncionarioDto>(), It.IsAny<Guid>()))
                .ReturnsAsync(responseEsperada);
            var controller = new FuncionarioController(mockService.Object);
            SimularAdminLogado(controller, "12345678-1234-1234-1234-123456789012");

            var dto = new RegistrarFuncionarioDto
            {
                Nome = "João Silva",
                Email = "joao@empresa.com",
                DataAdmissao = DateTime.Now,
                Salario = 5000
            };

            // Act
            var result = await controller.Registrar(dto);

            // Assert
            result.Should().BeOfType<CreatedAtActionResult>();
            var createdResult = result as CreatedAtActionResult;
            createdResult.StatusCode.Should().Be(201);
            createdResult.Value.Should().BeEquivalentTo(responseEsperada);
        }

        [Fact]
        public async Task Registrar_SemEmpresaNoToken_DeveRetornar401Unauthorized()
        {
            // Arrange
            var mockService = new Mock<IFuncionarioService>();
            var controller = new FuncionarioController(mockService.Object);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity())
                }
            };

            var dto = new RegistrarFuncionarioDto
            {
                Nome = "João Silva",
                Email = "joao@empresa.com",
                DataAdmissao = DateTime.Now,
                Salario = 3000
            };

            // Act
            var result = await controller.Registrar(dto);

            // Assert
            result.Should().BeOfType<UnauthorizedObjectResult>();
        }

        [Fact]
        public async Task Registrar_EmpresaNaoEncontrada_DeveRetornar400BadRequest()
        {
            // Arrange
            var mockService = new Mock<IFuncionarioService>();
            mockService
                .Setup(s => s.RegistrarAsync(It.IsAny<RegistrarFuncionarioDto>(), It.IsAny<Guid>()))
                .ThrowsAsync(new ArgumentException("Empresa não encontrada."));

            var controller = new FuncionarioController(mockService.Object);
            SimularAdminLogado(controller, "12345678-1234-1234-1234-123456789012");

            var dto = new RegistrarFuncionarioDto
            {
                Nome = "João Silva",
                Email = "joao@empresa.com",
                DataAdmissao = DateTime.Now,
                Salario = 5000
            };

            // Act
            var result = await controller.Registrar(dto);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task Registrar_NomeUsuarioEmUso_DeveRetornar409Conflict()
        {
            // Arrange
            var mockService = new Mock<IFuncionarioService>();
            mockService
                .Setup(s => s.RegistrarAsync(It.IsAny<RegistrarFuncionarioDto>(), It.IsAny<Guid>()))
                .ThrowsAsync(new InvalidOperationException("O nome de usuário 'joao.silva' já está em uso."));

            var controller = new FuncionarioController(mockService.Object);
            SimularAdminLogado(controller, "12345678-1234-1234-1234-123456789012");

            var dto = new RegistrarFuncionarioDto
            {
                Nome = "João Silva",
                Email = "joao@empresa.com",
                DataAdmissao = DateTime.Now,
                Salario = 5000
            };

            // Act
            var result = await controller.Registrar(dto);

            // Assert
            result.Should().BeOfType<ConflictObjectResult>();
        }
    }
}
