using DriveHub.Api.Data;
using DriveHub.Api.Domain.Entities;
using DriveHub.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DriveHub.Api.Repositories.Implementations
{
    public class EmpresaRepository : IEmpresaRepository
    {
        private readonly AppDbContext _context;

        public EmpresaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Empresa?> GetByIdAsync(Guid id)
        {
            return await _context.Empresas.FindAsync(id);
        }

        public async Task AddAsync(Empresa entity)
        {
            await _context.Empresas.AddAsync(entity);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Empresa?> ObterPorCnpjAsync(string cnpj)
        {
            return await _context.Empresas
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(e => e.Cnpj.Numero == cnpj);
        }
    }
}

