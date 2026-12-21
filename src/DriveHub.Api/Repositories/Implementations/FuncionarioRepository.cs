using DriveHub.Api.Data;
using DriveHub.Api.Domain.Entities;
using DriveHub.Api.Repositories.Cammon;
using DriveHub.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DriveHub.Api.Repositories.Implementations
{
    public class FuncionarioRepository : RepositoryBase<Funcionario>, IFuncionarioRepository
    {
        public FuncionarioRepository(AppDbContext context) : base(context) { }

        //Métodos específicos deste repositório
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