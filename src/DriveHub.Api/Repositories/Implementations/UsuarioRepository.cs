using DriveHub.Api.Data;
using DriveHub.Api.Domain.Entities;
using DriveHub.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DriveHub.Api.Repositories.Implementations
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> GetByIdAsync(Guid id)
        {
            return await _context.Usuarios.FindAsync(id);
        }

        public async Task AddAsync(Usuario entity)
        {
            await _context.Usuarios.AddAsync(entity);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Usuario?> ObterPorLoginAsync(string login)
        {
            var inputNormalizado = login.Trim().ToLower();

            return await _context.Usuarios
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Where(u => u.Ativo)
                .FirstOrDefaultAsync(u =>
                u.NomeUsuario.Equals(inputNormalizado, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Endereco.Equals(inputNormalizado, StringComparison.OrdinalIgnoreCase));
        }
    }
}
