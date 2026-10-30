using Castle.DynamicProxy;
using DriveHub.Api.Data;
using DriveHub.Api.DTOs.Auth;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace DriveHub.Api.Tests.IntegrationTests
{
    public class AuthApiTests : IClassFixture<DriveHubWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly DriveHubWebApplicationFactory _factory;

        //Config. inicial dos testes
        public AuthApiTests(DriveHubWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();

            //Limpar o banco de dados antes de cada teste para garantir um estado limpo
            using var scope = factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Database.EnsureDeleted(); //Apaga dados para garantir que cada teste comece com um estado limpo
            context.Database.EnsureCreated(); //Recria tabelas e esquema do banco de dados Limpos.
        }

        [Fact]
        public async Task RegistrarEmpresaValida_DeveRetornar201Created_E_PersistirNoDb() 
        {
            var dto = new RegistrarEmpresaDto
            {
                NomeEmpresa = "Empresa Integração Ltda",
                Cnpj = "11.444.777/0001-61", //Valido Matematicamente (Modulo 11)
                NomeUsuario = "admin_integracao",
                Email = "admin@integracao.com",
                Senha = "SenhaForte123!"
            };

            var response = await _client.PostAsJsonAsync("/api/auth/registrar", dto);

            if (response.StatusCode != HttpStatusCode.Created)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"O registro falhou com {response.StatusCode}. Detalhes do erro: {errorContent}");
            }

            response.StatusCode.Should().Be(HttpStatusCode.Created, "A resposta deve ser 201 Created"); 

            //validar corpo da resposta
            var content =  await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
            content.Should().ContainKey("mensagem");
            content["mensagem"].Should().Be("Empresa e Administrador registrados com sucesso!");

            //validar persistencia no banco de dados
            using var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var empresa = await context.Empresas.FirstOrDefaultAsync(u => u.Nome == "Empresa Integração Ltda");
            empresa.Should().NotBeNull("porque a empresa deve ter sido persistida");

            var usuario = await context.Usuarios
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.NomeUsuario == "admin_integracao");
            
            usuario.Should().NotBeNull("porque o usuário admin deve ter sido persistido");
            usuario.Perfil.Should().Be(DriveHub.Api.Domain.Enums.PerfilUsuario.Administrador);
        }

        [Fact]
        public async Task FluxoCompleto_RegistrarELogar_DeveRetornarTokenValido()


        {
            //Preparar Cadastro
            var dtoRegistro = new RegistrarEmpresaDto
            {
                NomeEmpresa = "Empresa Fluxo Completo Ltda",
                Cnpj = "11.444.777/0001-61", // CNPJ válido (Módulo 11)
                NomeUsuario = "admin_fluxo",
                Email = "admin@fluxo.com",
                Senha = "SenhaMuitoForte456!"
            };

            //Registrar via HTTP
            var responseRegistro = await _client.PostAsJsonAsync("/api/auth/registrar", dtoRegistro);

            //Detector de erro
            if (responseRegistro.StatusCode != HttpStatusCode.Created)
            {
                var errorContent = await responseRegistro.Content.ReadAsStringAsync();
                throw new Exception($"Registro no fluxo completo falhou com {responseRegistro.StatusCode}. Detalhes do erro: {errorContent}");
            }

            //Fazer login com credenciais enviadas via HTTP
            var dtoLogin = new LoginDto
            {
                Usuario = "admin_fluxo", //Controller deve aceitar NomeUsuaio ou Email.
                Senha = "SenhaMuitoForte456!"
            };

            var responseLogin = await _client.PostAsJsonAsync("/api/auth/login", dtoLogin);

            //validar se o token foi gerado e retornado no formato correto
            var contentLogin = await responseLogin.Content.ReadFromJsonAsync<DriveHub.Api.DTOs.Auth.AuthResponseDto>();

            contentLogin.Should().NotBeNull("A resposta deve conter um objeto AuthResponseDto");
            contentLogin.Token.Should().NotBeNullOrEmpty("O sistema deve retornar um JWT válido");
            contentLogin.NomeUsuario.Should().Be("admin_fluxo");
            contentLogin.Perfil.Should().Be("Administrador");
        }

        [Fact]
        public async Task Registar_CnpjInvalido_DeveRetornar400BadRequest()
        {
            //Preparar Dados Invalidos
            var dtoInvalido = new RegistrarEmpresaDto
            {
                NomeEmpresa = "Empresa CNPJ Invalido Ltda",
                Cnpj = "12.345.678/0001-96", // CNPJ matematicamente inválido (Módulo 11 falha)
                NomeUsuario = "admin_invalido",
                Email = "admin@invalido.com",
                Senha = "SenhaForte123!"
            };

            //Tentar Registrar via HTTP
            var response = await _client.PostAsJsonAsync("/api/auth/registrar", dtoInvalido);

            //Validar Resposta HTTP de erro
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest, "por que o CNPJ é matematicamente inválido, deve ser rejeitado pelo dominio.");

            //validar se a mensagem de erro do VO chegou corretamente ao cliente
            var content = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
            content.Should().ContainKey("erro", "porque o controller deve mapear a ArgumentException para um objeto de erro");
            content["erro"].Should().Contain("CNPJ inválido", "porque a mensagem deve ser clara sobre o motivo da falha");
        }

        [Fact]
        public async Task Registrar_EmailDuplicado_DeveRetornar400BadRequest()
        {
            //Registrar uma empresa
            var dtoEmpresaOriginal = new RegistrarEmpresaDto
            {
                NomeEmpresa = "Empresa Original Ltda",
                Cnpj = "11.444.777/0001-61",
                NomeUsuario = "admin_original",
                Email = "admin@original.com",
                Senha = "SenhaForte123!"
            };

            var responseOriginal = await _client.PostAsJsonAsync("/api/auth/registrar", dtoEmpresaOriginal);
            responseOriginal.StatusCode.Should().Be(HttpStatusCode.Created, "O primeiro registro deve funcionar");

            //Tentar registrar outra empresa com mesmo email
            var dtoDuplicado = new RegistrarEmpresaDto
            {
                NomeEmpresa = "Empresa Duplicada Ltda",
                Cnpj = "11.222.333/0001-44", // CNPJ diferente
                NomeUsuario = "admin_duplicado",
                Email = "admin@original.com", // MESMO email do registro anterior
                Senha = "SenhaForte456!"
            };

            var responseDuplicado = await _client.PostAsJsonAsync("/api/auth/registrar", dtoDuplicado);

            //Validar que o sistema rejeito registro com email duplicado
            responseDuplicado.StatusCode.Should().Be(HttpStatusCode.BadRequest, "porque o email já foi cadastrado");

            var content = await responseDuplicado.Content.ReadFromJsonAsync<Dictionary<string, string>>();
            content.Should().ContainKey("erro", "porque o controller deve retornar uma mensagem de erro");
        }
    }
}
