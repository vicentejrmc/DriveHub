using DriveHub.Api.Domain.Entities;

namespace DriveHub.Api.Repositories.Interfaces
{
    public interface IFuncionarioRepository : IRepositoryBase<Funcionario>
    {
        Task<List<Funcionario>> ObterTodosPorEmpresaAsync(Guid empresaId);
        Task<Funcionario?> ObterPorUsuarioIdAsync (Guid usuarioId);
    }
}
