using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace DriveHub.Api.Extensions
{
    public static class AuthExtensions
    {
        public static IServiceCollection AddJwtAuthentication(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // 1. Lê as configurações do JWT (appsettings.json + User Secrets)
            var jwtSettings = configuration.GetSection("JwtSettings");
            var secretKey = configuration["JwtSettings:SecretKey"];

            // 2. Configura o motor de autenticação
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,              // Foi emitido por uma fonte confiável?
                    ValidateAudience = true,            // Foi emitido para o público correto (front-end)?
                    ValidateLifetime = true,            // O token ainda é válido (não expirou)?
                    ValidateIssuerSigningKey = true,    // A chave de assinatura é válida?

                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"],

                    // Converte a chave secreta em bytes para criar a chave de assinatura simétrica
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
                };
            });

            return services;
        }
    }
}
