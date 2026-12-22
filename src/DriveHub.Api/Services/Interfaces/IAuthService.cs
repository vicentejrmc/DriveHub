using DriveHub.Api.Domain.Entities;
using DriveHub.Api.DTOs.Auth;

namespace DriveHub.Api.Services.Interfaces
{
    public interface IAuthService
    {
        Task<Usuario> RegistrarAsync(RegistrarEmpresaDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task TrocarSenhaAsync(Guid usuarioId, TrocarSenhaDto dto);
    }
}
