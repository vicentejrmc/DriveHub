using DriveHub.Api.Domain.Entities;
using DriveHub.Api.Domain.Enums;
using DriveHub.Api.Domain.ValueObjects;
using DriveHub.Api.DTOs.Auth;
using DriveHub.Api.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IEmpresaRepository _empresaRepository;
        private readonly IConfiguration _configuration;

        public AuthController(
            IUsuarioRepository usuarioRepository,
            IEmpresaRepository empresaRepository,
            IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _empresaRepository = empresaRepository;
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

                await _empresaRepository.AddAsync(empresa);
                await _usuarioRepository.SaveChangesAsync();

                // REGRA DE NEGÓCIO: O primeiro usuário é sempre Administrador da empresa recém-criada.
                var usuario = new Usuario(
                    empresa.Id,
                    dto.NomeUsuario,
                    email,
                    senha,
                    PerfilUsuario.Administrador
                );

                await _usuarioRepository.AddAsync(usuario);
                await _usuarioRepository.SaveChangesAsync();

                return CreatedAtAction(
                    nameof(Registrar),
                    new { id = empresa.Id },
                    new { mensagem = "Empresa e Administrador registrados com sucesso!" }
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { erro = "Ocorreu um erro interno no servidor." });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var usuario = await _usuarioRepository.ObterPorLoginAsync(dto.Usuario);

            if (usuario == null || !usuario.Senha.VerificarSenha(dto.Senha))
            {
                return Unauthorized(new { erro = "Usuário ou senha inválidos." });
            }

            var token = GerarTokenJwt(usuario);

            return Ok(new AuthResponseDto
            {
                Token = token,
                NomeUsuario = usuario.NomeUsuario,
                Perfil = usuario.Perfil.ToString()
            });
        }

        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            return Ok(new { mensagem = "Logout realizado com sucesso." });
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
                new Claim("EmpresaId", usuario.EmpresaId.ToString()),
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