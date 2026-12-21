using DriveHub.Api.Repositories.Implementations;
using DriveHub.Api.Repositories.Interfaces;
using DriveHub.Api.Services.Implementation;
using DriveHub.Api.Services.Interfaces;

namespace DriveHub.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services)
        {
            //Repositories
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IEmpresaRepository, EmpresaRepository>();
            services.AddScoped<IFuncionarioRepository, FuncionarioRepository>();

            //Services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IFuncionarioService, FuncionarioService>();

            return services;
        }
    }
}
