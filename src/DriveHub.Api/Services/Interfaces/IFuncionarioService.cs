using DriveHub.Api.Domain.Enums;
using DriveHub.Api.DTOs.Funcionario;

namespace DriveHub.Api.Services.Interfaces
{
    public interface IFuncionarioService
    {
        Task<FuncionarioRegistradoResponseDto> RegistrarAsync(RegistrarFuncionarioDto dto, Guid empresaId);
        Task<List<FuncionarioResponseDto>> ListarAsync(Guid empresaId, Guid usuarioLogadoId, PerfilUsuario perfil);
        Task<FuncionarioResponseDto> ObterPorIdAsync(Guid id, Guid empresaId, Guid usuarioLogadoId, PerfilUsuario perfil);
        Task EditarAsync(Guid id, EditarFuncionarioDto dto, Guid empresaId, Guid usuarioLogadoId, PerfilUsuario perfil);
        Task DesativarAsync(Guid id, Guid empresaId, PerfilUsuario perfil);
        Task AtivarAsync(Guid id, Guid empresaId, PerfilUsuario perfil);
        Task ExcluirAsync(Guid id, Guid empresaId, PerfilUsuario perfil);
    }
}
