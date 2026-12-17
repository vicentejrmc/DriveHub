using DriveHub.Api.Domain.Entities;

namespace DriveHub.Api.Repositories.Interfaces
{
    public interface IEmpresaRepository : IRepositoryBase<Empresa>
    {
        Task<Empresa?> ObterPorCnpjAsync(string cnpj);
    }
}
