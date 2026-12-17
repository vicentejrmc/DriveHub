using DriveHub.Api.Domain.Entities;

namespace DriveHub.Api.Repositories.Interfaces
{
    public interface IUsuarioRepository : IRepositoryBase<Usuario>
    {
        Task<Usuario?> ObterPorLoginAsync(string login);
    }
}
