using DriveHub.Api.DTOs.Funcionario;
using DriveHub.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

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
                    return Unauthorized(new { erro = "Empresa não indentificada no token" });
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

    }
}
