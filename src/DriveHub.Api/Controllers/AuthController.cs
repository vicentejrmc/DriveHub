using DriveHub.Api.DTOs.Auth;
using DriveHub.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DriveHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] RegistrarEmpresaDto dto)
        {
            try
            {
                var usuario = await _authService.RegistrarAsync(dto);

                return CreatedAtAction(
                    nameof(Registrar),
                    new { id = usuario.EmpresaId },
                    new { mensagem = "Empresa e usuário registrados com sucesso."}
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
            try
            {
                var response = await _authService.LoginAsync(dto);
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { erro = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { erro = "Ocorreu um erro interno no servidor." });
            }
        }

        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            return Ok(new { mensagem = "Logout realizado com sucesso." });
        }

        [HttpPost("trocar-senha")]
        [Authorize]
        public async Task<IActionResult> TrocarSenha([FromBody] TrocarSenhaDto dto)
        {
            try
            {
                var usuarioIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (usuarioIdClaim == null)
                {
                    return Unauthorized(new { erro = "Usuário não identificado no token." });
                }

                var usuarioId = Guid.Parse(usuarioIdClaim.Value);

                await _authService.TrocarSenhaAsync(usuarioId, dto);

                return Ok(new { mensagem = "Senha alterada com sucesso." });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { erro = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    erro = "Ocorreu um erro interno no servidor."
                });
            }
        }
    }
}