using DriveHub.Api.DTOs.Funcionario;

namespace DriveHub.Api.Services.Interfaces
{
    public interface IFuncionarioService
    {
        Task<FuncionarioCadastradoResponseDto> RegistrarAsync(RegistrarFuncionarioDto dto, Guid empresaId);
    }
}
