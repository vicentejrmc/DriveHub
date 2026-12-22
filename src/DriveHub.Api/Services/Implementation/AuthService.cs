using DriveHub.Api.Domain.Entities;
using DriveHub.Api.Domain.Enums;
using DriveHub.Api.Domain.ValueObjects;
using DriveHub.Api.DTOs.Auth;
using DriveHub.Api.Repositories.Interfaces;
using DriveHub.Api.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DriveHub.Api.Services.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IEmpresaRepository _empresaRepository;
        private readonly IConfiguration _configuration;


        public AuthService(
            IUsuarioRepository usuarioRepository,
            IEmpresaRepository empresaRepository,
            IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _empresaRepository = empresaRepository;
            _configuration = configuration;
        }

        public async Task<Usuario> RegistrarAsync(RegistrarEmpresaDto dto)
        {
            var cnpj = new Cnpj(dto.Cnpj);
            var email = new Email(dto.Email);
            var senha = new Senha(dto.Senha);

            var empresa = new Empresa(dto.NomeEmpresa, cnpj);

            var usuario = new Usuario(
                empresa.Id,
                dto.NomeUsuario,
                email,
                senha,
                PerfilUsuario.Administrador,
                primeiroAcesso: false
                );

            await _empresaRepository.AddAsync(empresa);
            await _usuarioRepository.AddAsync(usuario);

            await _empresaRepository.SaveChangesAsync();

            return usuario;

        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var usuario = await _usuarioRepository.ObterPorLoginAsync(dto.Usuario);

            if (usuario == null || !usuario.Senha.VerificarSenha(dto.Senha))
            {
                throw new UnauthorizedAccessException("Usuário ou senha inválidos.");
            }

            var token = GerarTokenJwt(usuario);

            return new AuthResponseDto
            {
                Token = token,
                NomeUsuario = usuario.NomeUsuario,
                Perfil = usuario.Perfil.ToString(),
                PrimeiroAcesso = usuario.PrimeiroAcesso
            };
        }

        public async Task TrocarSenhaAsync(Guid usuarioId, TrocarSenhaDto dto)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(usuarioId);

            if(usuario == null) { throw new ArgumentException("Usuario não encontrato."); }

            if (!usuario.Senha.VerificarSenha(dto.SenhaAtual))
            {
                throw new UnauthorizedAccessException("A senha atual está incorreta.");
            }

            var novaSenha = new Senha(dto.NovaSenha);

            usuario.AtualizarSenha(novaSenha);
            usuario.MarcarPrimeiroAcessoConcluido();

            await _usuarioRepository.SaveChangesAsync();
        }

        private string GerarTokenJwt(Usuario usuario) 
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]));
            var credentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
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
