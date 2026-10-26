using DriveHub.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DriveHub.Api.Tests.IntegrationTests
{
    public class DriveHubWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // 1. Remover o DbContext real
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));

                // Remove o registro do AppDbContext real (que apontaria para o SQL)
                if (descriptor != null)
                    services.Remove(descriptor);

                // 2. Adicionar o DbContext em memória
                // Adiciona o AppDbContext com InMemoryDatabase para testes de integração
                services.AddDbContext<AppDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("IntegrationTestDb");
                    });

                // 3. Garantir que o banco de dados InMemory seja criado (LIMPO) antes de cada teste
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.EnsureCreated(); // Cria o schema do banco de dados InMemory
            });
        }
    }
}
