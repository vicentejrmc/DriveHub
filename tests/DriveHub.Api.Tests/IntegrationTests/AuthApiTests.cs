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
    }
}
