using DriveHub.Api.DTOs.Funcionario;

namespace DriveHub.Api.Services.Interfaces
{
    public interface IFuncionarioService
    {
        Task<FuncionarioRegistradoResponseDto> RegistrarAsync(RegistrarFuncionarioDto dto, Guid empresaId);
    }
}
