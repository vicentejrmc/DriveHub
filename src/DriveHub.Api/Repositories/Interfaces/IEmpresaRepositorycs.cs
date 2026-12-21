using DriveHub.Api.Domain.Entities;
using DriveHub.Api.Repositories.Cammon;

namespace DriveHub.Api.Repositories.Interfaces
{
    public interface IEmpresaRepository : IRepositoryBase<Empresa>
    {
        Task<Empresa?> ObterPorCnpjAsync(string cnpj);
    }
}
