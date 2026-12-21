using DriveHub.Api.Domain.Entities;
using DriveHub.Api.Repositories.Cammon;

namespace DriveHub.Api.Repositories.Interfaces
{
    public interface IUsuarioRepository : IRepositoryBase<Usuario>
    {
        Task<Usuario?> ObterPorLoginAsync(string login);
    }
}
