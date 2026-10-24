using DriveHub.Api.Controllers;
using DriveHub.Api.Data;
using DriveHub.Api.DTOs.Auth;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;

namespace DriveHub.Api.Tests.UnitTests.Controllers
{
    public class AuthControllerTests
    {
        [Fact]
        public void RegistrarDadosInvalidos_DeveRetornar_400BadRequest()
        {
            // A. Criamos as opções VAZIAS para satisfazer o construtor do AppDbContext
            var options = new DbContextOptionsBuilder<AppDbContext>().Options;

            //Mock de dependencias do AuthController (Dublês)
            var mockContext = new Mock<AppDbContext>(options);
            var mockConfiguration = new Mock<IConfiguration>();

            //iniciando construtor do controller com Mock
            var controller = new AuthController(mockContext.Object, mockConfiguration.Object);

            //Preparandos DTOs inválidos para o teste
            var dtoInvalido = new RegistrarEmpresaDto
            {
                NomeEmpresa = "Empresa Teste",
                Cnpj = "12.345.678/0001-96", // CNPJ inválido: Cálculo mod11 incorreto
                NomeUsuario = "Usuario Teste",
                Email = "teste@Teste.com",
                Senha = "Senha123" 
            };

            //Executando o método Registrar do AuthController com DTO inválido
            var result = controller.Registrar(dtoInvalido).Result; // .Result para capturar o restultado,
                                                                   // por que o método é assíncrono e falha antes do await
            result.Should().BeOfType<BadRequestObjectResult>("Dados invalidos devem retornar 400");
            
            //Verificando se o resultado é 400 Bad Request
            var badRequestResult = result as BadRequestObjectResult;
            badRequestResult.StatusCode.Should().Be(400);

        }
    }
}
