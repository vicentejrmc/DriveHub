using DriveHub.Api.Domain.Enums;
using DriveHub.Api.DTOs.Funcionario;
using DriveHub.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DriveHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FuncionarioController : ControllerBase
    {
        private readonly IFuncionarioService _funcionarioService;

        public FuncionarioController(IFuncionarioService funcionarioService)
        {
            _funcionarioService = funcionarioService;
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Registrar([FromBody] RegistrarFuncionarioDto dto)
        {
            try
            {
                var empresaIdClaim = User.FindFirst("EmpresaId");
                if (empresaIdClaim == null)
                {
                    return Unauthorized(new { erro = "Empresa não identificada no token." });
                }

                var empresaId = Guid.Parse(empresaIdClaim.Value);

                var response = await _funcionarioService.RegistrarAsync(dto, empresaId);

                return CreatedAtAction(nameof(Registrar), new { id = response.NomeUsuario }, response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { erro = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { erro = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { erro = "Ocorreu um erro interno no servidor." });
            }
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Listar()
        {
            var dadosEmpresa = ObterDadosDoToken();

            if (dadosEmpresa.EmpresaId == null || dadosEmpresa.UsuarioId == null || dadosEmpresa.Perfil == null)
            {
                return Unauthorized(new { erro = "Empresa não identificada no token." });
            }

            var funcionarios = await _funcionarioService.ListarAsync(
                dadosEmpresa.EmpresaId.Value,
                dadosEmpresa.UsuarioId.Value,
                dadosEmpresa.Perfil.Value
                );

            return Ok(funcionarios);

        }

        [HttpGet("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> ObterPorId(Guid id)
        {
            try
            {
                var dadosFuncionario = ObterDadosDoToken();

                if (dadosFuncionario.EmpresaId == null || dadosFuncionario.UsuarioId == null || dadosFuncionario.Perfil == null)
                {
                    return Unauthorized(new { erro = "Empresa não identificada no token." });
                }

                var funcionario = await _funcionarioService.ObterPorIdAsync(
                    id,
                    dadosFuncionario.EmpresaId.Value,
                    dadosFuncionario.UsuarioId.Value,
                    dadosFuncionario.Perfil.Value
                    );

                return Ok(funcionario);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = "Ocorreu um erro interno no servidor." });
            }
        }

        [HttpPut("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> Editar(Guid id, [FromBody] EditarFuncionarioDto dto) 
        {
            try
            {
                var dadosFuncionario = ObterDadosDoToken();

                if (dadosFuncionario.EmpresaId == null || dadosFuncionario.UsuarioId == null || dadosFuncionario.Perfil == null)
                    return Unauthorized(new { erro = "Empresa não identificada no token." });

                await _funcionarioService.EditarAsync(
                    id,
                    dto,
                    dadosFuncionario.EmpresaId.Value,
                    dadosFuncionario.UsuarioId.Value,
                    dadosFuncionario.Perfil.Value
                    );

                return Ok(new { mensagem = "Funcionario atualizado com sucesso." });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = "Ocorreu um erro interno no servidor." });
            }
        }

        [HttpPatch("{id:guid}/desativar")]
        [Authorize]
        public async Task<IActionResult> Desativar(Guid id)
        {
            try
            {
                var dadosFuncionario = ObterDadosDoToken();

                if (dadosFuncionario.EmpresaId == null || dadosFuncionario.Perfil == null)
                    return Unauthorized(new { erro = "Dados não identificados no token." });

                await _funcionarioService.DesativarAsync(
                    id,
                    dadosFuncionario.EmpresaId.Value,
                    dadosFuncionario.Perfil.Value
                );

                return Ok(new { mensagem = "Funcionario desativado com sucesso." });
            }
            catch(ArgumentException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
            catch (Exception)
            {
                return StatusCode(500, new { erro = "Ocorreu um erro interno no servidor." });
            }
        }

        [HttpPatch("{id:guid}/ativar")]
        [Authorize]
        public async Task<IActionResult> Ativar(Guid id)
        {
            try
            {
                var dadosFuncionario = ObterDadosDoToken();

                if (dadosFuncionario.EmpresaId == null || dadosFuncionario.Perfil == null)
                    return Unauthorized(new { erro = "Dados não identificados no token." });

                await _funcionarioService.AtivarAsync(
                    id,
                    dadosFuncionario.EmpresaId.Value,
                    dadosFuncionario.Perfil.Value
                );

                return Ok(new { mensagem = "Funcionario ativado com sucesso." });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
            catch (Exception)
            {
                return StatusCode(500, new { erro = "Ocorreu um erro interno no servidor." });
            }
        }

        [HttpDelete("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> Excluir(Guid id) 
        {
            try
            {
                var dadosFuncionario = ObterDadosDoToken();

                if (dadosFuncionario.EmpresaId == null || dadosFuncionario.Perfil == null)
                    return Unauthorized(new { erro = "Dados não identificados no token." });

                await _funcionarioService.ExcluirAsync(
                    id,
                    dadosFuncionario.EmpresaId.Value,
                    dadosFuncionario.Perfil.Value
                );

                return Ok(new { mensagem = "Funcionario Excluído com sucesso." });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { erro = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { erro = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
            catch (Exception)
            {
                return StatusCode(500, new { erro = "Ocorreu um erro interno no servidor." });
            }
        }


        //Helper: Listar ObterPorId e Editar
        private (Guid? EmpresaId, Guid? UsuarioId, PerfilUsuario? Perfil) ObterDadosDoToken()
        {
            var empresaIdClaim = User.FindFirst("EmpresaId");
            var usuarioIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            var perfilClaim = User.FindFirst("Perfil");

            Guid? empresaId = empresaIdClaim != null ? Guid.Parse(empresaIdClaim.Value) : null;
            Guid? usuarioId = usuarioIdClaim != null ? Guid.Parse(usuarioIdClaim.Value) : null;

            PerfilUsuario? perfil = null;
            if (perfilClaim != null)
            {
                Enum.TryParse<PerfilUsuario>(perfilClaim.Value, out var p);
                perfil = p;
            }

            return (empresaId, usuarioId, perfil);
        }

    }
}
