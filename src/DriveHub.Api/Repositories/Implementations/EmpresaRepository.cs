using DriveHub.Api.Data;
using DriveHub.Api.Domain.Entities;
using DriveHub.Api.Repositories.Cammon;
using DriveHub.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DriveHub.Api.Repositories.Implementations
{
    public class EmpresaRepository : RepositoryBase<Empresa>, IEmpresaRepository
    {
        public EmpresaRepository(AppDbContext context) : base(context) { }

        //Método específico deste repositório
        public async Task<Empresa?> ObterPorCnpjAsync(string cnpj)
        {
            return await _context.Empresas
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(e => e.Cnpj.Numero == cnpj);
        }
    }
}