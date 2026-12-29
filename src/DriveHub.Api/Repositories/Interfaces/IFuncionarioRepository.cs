using DriveHub.Api.Domain.Entities;
using DriveHub.Api.Repositories.Cammon;

namespace DriveHub.Api.Repositories.Interfaces
{
    public interface IFuncionarioRepository : IRepositoryBase<Funcionario>
    {
        Task<List<Funcionario>> ObterTodosPorEmpresaAsync(Guid empresaId);
        Task<Funcionario?> ObterPorUsuarioIdAsync (Guid usuarioId);
        //Método stub para validar aluguel em aberto
        Task<bool> PossuiAluguelEmAberto(Guid funcionarioId);
    }
}
