using DriveHub.Api.Data;
using DriveHub.Api.Domain.Entities;
using DriveHub.Api.Domain.Enums;
using DriveHub.Api.Domain.ValueObjects;
using DriveHub.Api.DTOs.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DriveHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] RegistrarEmpresaDto dto)
        {
            try
            {
                var cnpj = new Cnpj(dto.Cnpj);
                var email = new Email(dto.Email);
                var senha = new Senha(dto.Senha);

                var empresa = new Empresa(dto.NomeEmpresa, cnpj);

                // REGRA DE NEGÓCIO: O primeiro usuário é sempre Administrador da empresa recém-criada.
                var usuario = new Usuario(
                    empresa.Id,
                    dto.NomeUsuario,
                    email,
                    senha,
                    PerfilUsuario.Administrador
                );

                _context.Empresas.Add(empresa);
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();

                return CreatedAtAction(
                    nameof(Registrar),
                    new { id = empresa.Id },
                    new { mensagem = "Empresa e Administrador registrados com sucesso!" }
                );
            }
            catch (ArgumentException ex)
            {
                // Mapeia exceções de validação do Domínio (Value Objects) para HTTP 400.
                return BadRequest(new { erro = ex.Message });
            }
            catch (Exception)
            {
                // SEGURANÇA: Nunca expor detalhes do erro real (ex: falha de banco) para o cliente.
                return StatusCode(500, new { erro = "Ocorreu um erro interno no servidor." });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            // PERFORMANCE: AsNoTracking() evita que o EF Core rastreie a entidade, 
            // economizando memória e CPU, pois é apenas uma leitura.
            var usuario = await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email.Endereco == dto.Usuario.ToLower() && u.Ativo);

            // SEGURANÇA: Mensagem genérica para evitar ataque de enumeração de usuários.
            if (usuario == null || !usuario.Senha.VerificarSenha(dto.Senha))
            {
                return Unauthorized(new { erro = "Usuário ou senha inválidos." });
            }

            var token = GerarTokenJwt(usuario);

            // ARQUITETURA: Retorna apenas o DTO, nunca a entidade de domínio completa.
            return Ok(new AuthResponseDto
            {
                Token = token,
                NomeUsuario = usuario.NomeUsuario,
                Perfil = usuario.Perfil.ToString()
            });
        }

        private string GerarTokenJwt(Usuario usuario)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]));
            var credentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Email.Endereco),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                
                // ARQUITETURA: Claim essencial para o filtro global de Multi-Tenancy no AppDbContext.
                new Claim("EmpresaId", usuario.EmpresaId.ToString()),
                
                // CONTRATO: Informa ao Frontend o perfil para gerenciar permissões de tela.
                new Claim("Perfil", usuario.Perfil.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpirationInMinutes"])),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}