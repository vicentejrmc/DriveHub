using DriveHub.Api.Data;
using DriveHub.Api.Domain.Entities;
using DriveHub.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DriveHub.Api.Repositories.Implementations
{
    public class FuncionarioRepository : IFuncionarioRepository
    {
        private readonly AppDbContext _context;

        public FuncionarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Funcionario?> GetByIdAsync(Guid id)
        {
            return await _context.Funcionarios
                .Include(f => f.Usuario)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task AddAsync(Funcionario entity)
        {
            await _context.Funcionarios.AddAsync(entity);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<Funcionario>> ObterTodosPorEmpresaAsync(Guid empresaId)
        {
            return await _context.Funcionarios
                .Include(f => f.Usuario)
                .Where(f => f.EmpresaId == empresaId)
                .ToListAsync();
        }

        public async Task<Funcionario?> ObterPorUsuarioIdAsync(Guid usuarioId)
        {
            return await _context.Funcionarios
                .Include(f => f.Usuario)
                .FirstOrDefaultAsync(f => f.UsuarioId == usuarioId);
        }
    }
}