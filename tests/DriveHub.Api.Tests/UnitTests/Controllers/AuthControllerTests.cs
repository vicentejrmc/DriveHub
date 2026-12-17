using DriveHub.Api.Controllers;
using DriveHub.Api.Data;
using DriveHub.Api.Domain.Entities;
using DriveHub.Api.Domain.Enums;
using DriveHub.Api.Domain.ValueObjects;
using DriveHub.Api.DTOs.Auth;
using DriveHub.Api.Repositories.Implementations;
using DriveHub.Api.Repositories.Interfaces;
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
            var mockUsuaioRepo = new Mock<IUsuarioRepository>();
            var mockEmpresaRepo = new Mock<IEmpresaRepository>();
            var mockConfiguration = new Mock<IConfiguration>();

            var controller = new AuthController(mockUsuaioRepo.Object, mockEmpresaRepo.Object, mockConfiguration.Object);

            var dtoInvalido = new RegistrarEmpresaDto
            {
                NomeEmpresa = "Empresa Teste",
                Cnpj = "12.345.678/0001-96", 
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

        [Fact]
        public async Task Login_SenhaIncorreta_DeveRetornar401Unauthorized()
        {
            //Banco de dados em memória para testes
            var option = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb_LoginSenhaIncorreta")
                .Options;

            //Instancia do o contexto do banco de dados em memória
            using var context = new AppDbContext(option);

            //Adicionando um usuário válido no banco de dados em memória
            var empresa = new Empresa("EmpresaTeste", new Cnpj("12.345.678/0001-95"));
            context.Empresas.Add(empresa);
            await context.SaveChangesAsync();

            var usuario = new Usuario(
                empresa.Id,
                "admin_drivehub",
                new Email("admin@drivehub.com"),
                new Senha("SenhaCorreta123"),
                PerfilUsuario.Administrador
            );
            context.Usuarios.Add(usuario);
            await context.SaveChangesAsync();

            //Mock de dependencias do AuthController (Dublês)
            var mockConfiguration = new Mock<IConfiguration>();
            var usuarioRepo = new UsuarioRepository(context);
            var empresaRepo = new EmpresaRepository(context);
            var controller = new AuthController(usuarioRepo, empresaRepo, mockConfiguration.Object);

            //Preparando DTO de login com senha incorreta
            var loginDto = new LoginDto
            {
                Usuario = "admin_drivehub",
                Senha = "SenhaIncorreta123"
            };

            var result = await controller.Login(loginDto);

            result.Should().BeOfType<UnauthorizedObjectResult>("Senha enviada não corresponde à senha cadastrada");

            var unauthorizedResult = result as UnauthorizedObjectResult;
            unauthorizedResult.StatusCode.Should().Be(401);
        }

        [Fact]
        public async Task Login_UsuarioInexistente_DeveRetornar401Unauthorized()
        {

            // Banco de dados em memória para teste
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb_UsuarioInexistente")
                .Options;

            using var context = new AppDbContext(options);

            // Adicionando uma empresa no banco de dados em memória (mas sem usuários)
            var empresa = new Empresa("Empresa Fantasma Ltda", new Cnpj("11.444.777/0001-61"));
            context.Empresas.Add(empresa);
            await context.SaveChangesAsync();

            // Mock da IConfiguration e instância do Controller
            var mockConfiguration = new Mock<IConfiguration>();
            var usuarioRepo = new UsuarioRepository(context);
            var empresaRepo = new EmpresaRepository(context);
            var controller = new AuthController(usuarioRepo, empresaRepo, mockConfiguration.Object);

            // DTO de Login tentando acessar um usuário que NÃO existe no banco
            var loginDto = new LoginDto
            {
                Usuario = "usuario_que_nao_existe",
                Senha = "QualquerSenha123!"
            };

            var result = await controller.Login(loginDto);

            result.Should().BeOfType<UnauthorizedObjectResult>("O usuário não foi encontrado no banco de dados");

            var unauthorizedResult = result as UnauthorizedObjectResult;
            unauthorizedResult.StatusCode.Should().Be(401);
        }

        [Fact]
        public async Task Login_CredenciaisValidas_DeveRetornar200OkComToken()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb_LoginValido")
                .Options;

            using var context = new AppDbContext(options);

            // Criar empresa e usuário válido
            var empresa = new Empresa("Empresa Sucesso Ltda", new Cnpj("11.444.777/0001-61"));
            context.Empresas.Add(empresa);
            await context.SaveChangesAsync();

            var senhaCorreta = "SenhaForte123!";
            var usuario = new Usuario(
                empresa.Id,
                "admin_sucesso",
                new Email("admin@sucesso.com"),
                new Senha(senhaCorreta),
                PerfilUsuario.Administrador
            );
            context.Usuarios.Add(usuario);
            await context.SaveChangesAsync();

            // Configurando o Mock especifico para a Seção de configurações do JWT ---
            var mockJwtSettingsSection = new Mock<IConfigurationSection>();

            mockJwtSettingsSection.Setup(s => s["Issuer"]).Returns("DriveHubTest");
            mockJwtSettingsSection.Setup(s => s["Audience"]).Returns("DriveHubUsersTest");
            mockJwtSettingsSection.Setup(s => s["ExpirationInMinutes"]).Returns("60");

            var mockConfiguration = new Mock<IConfiguration>();

            mockConfiguration.Setup(c => c["JwtSettings:SecretKey"])
                .Returns("minha-chave-secreta-super-forte-com-mais-de-32-caracteres-12345678");

            mockConfiguration.Setup(c => c.GetSection("JwtSettings"))
                .Returns(mockJwtSettingsSection.Object);

            var usuarioRepo = new UsuarioRepository(context);
            var empresaRepo = new EmpresaRepository(context);
            var controller = new AuthController(usuarioRepo, empresaRepo, mockConfiguration.Object);

            // DTO com as credenciais EXATAS que cadastramos 
            var loginDto = new LoginDto
            {
                Usuario = "admin_sucesso",
                Senha = senhaCorreta
            };

            var result = await controller.Login(loginDto);

            result.Should().BeOfType<OkObjectResult>("porque as credenciais estão corretas");

            var okResult = result as OkObjectResult;
            okResult.StatusCode.Should().Be(200);

            //Validar que o objeto de retorno é do tipo AuthResponseDto e tem um Token
            okResult.Value.Should().BeOfType<AuthResponseDto>();

            var response = okResult.Value as AuthResponseDto;
            response.Token.Should().NotBeNullOrEmpty("o sistema deve gerar um JWT válido");
            response.NomeUsuario.Should().Be("admin_sucesso");
        }
    }
}
